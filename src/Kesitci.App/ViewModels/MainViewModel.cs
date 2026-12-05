using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

public enum Step { Tools, Clip, Frame, Text, Done }

public sealed partial class StepItem(int number, string title) : ObservableObject
{
    public int Number { get; } = number;
    public string Title { get; } = title;
    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private bool _isDone;
}

/// <summary>Tek pencerelik akışın tamamı. Adımlara özgü kısımlar diğer partial dosyalarda.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly IAppLog _log;
    private readonly SettingsService _settings;
    private readonly IToolLocator _tools;
    private readonly IDownloadService _download;
    private readonly IMediaProbe _probe;
    private readonly IVerticalRenderService _render;
    private readonly IClipFolderService _folders;
    private readonly UiService _ui;
    private readonly DispatcherTimer _infoTimer = new() { Interval = TimeSpan.FromSeconds(5) };

    private CancellationTokenSource? _operationCts;
    private Task _currentOperation = Task.CompletedTask;
    private Clip? _clip;

    public MainViewModel(IAppLog log, SettingsService settings, IToolLocator tools, IDownloadService download,
        IMediaProbe probe, IVerticalRenderService render, IClipFolderService folders, UiService ui)
    {
        _log = log;
        _settings = settings;
        _tools = tools;
        _download = download;
        _probe = probe;
        _render = render;
        _folders = folders;
        _ui = ui;
        _infoTimer.Tick += (_, _) => { InfoMessage = null; _infoTimer.Stop(); };
    }

    public ObservableCollection<StepItem> Steps { get; } =
        [new(1, Strings.StepClip), new(2, Strings.StepFrame), new(3, Strings.StepText)];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsToolsStep), nameof(IsClipStep), nameof(IsFrameStep), nameof(IsTextStep), nameof(IsDoneStep), nameof(ShowStepBar))]
    private Step _step = Step.Clip;

    public bool IsToolsStep => Step == Step.Tools;
    public bool IsClipStep => Step == Step.Clip;
    public bool IsFrameStep => Step == Step.Frame;
    public bool IsTextStep => Step == Step.Text;
    public bool IsDoneStep => Step == Step.Done;
    public bool ShowStepBar => Step != Step.Tools;

    partial void OnStepChanged(Step value)
    {
        var index = value switch { Step.Clip => 1, Step.Frame => 2, Step.Text => 3, Step.Done => 4, _ => 0 };
        foreach (var item in Steps)
        {
            item.IsActive = item.Number == index;
            item.IsDone = item.Number < index;
        }
    }

    // ---- Uzun işlem durumu ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand), nameof(RenderCommand), nameof(SaveCommand), nameof(OpenExistingFolderCommand),
        nameof(ResumeCommand), nameof(BackToFrameCommand), nameof(OpenSettingsCommand))]
    private bool _isBusy;

    public bool IsIdle => !IsBusy;

    [ObservableProperty] private double _progressValue;
    [ObservableProperty] private bool _progressIndeterminate;
    [ObservableProperty] private string _progressText = "";

    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private string? _infoMessage;

    /// <summary>Uzun bir işi meşgul durumda, iptal edilebilir şekilde çalıştırır ve hataları insan diliyle gösterir.</summary>
    private Task RunOperationAsync(Func<CancellationToken, Task> work)
    {
        _currentOperation = RunCore(work);
        return _currentOperation;
    }

    private async Task RunCore(Func<CancellationToken, Task> work)
    {
        ErrorMessage = null;
        ProgressValue = 0;
        ProgressIndeterminate = true;
        ProgressText = "";
        _operationCts = new CancellationTokenSource();
        IsBusy = true;
        try
        {
            await work(_operationCts.Token);
        }
        catch (OperationCanceledException)
        {
            _log.Info("İşlem kullanıcı tarafından iptal edildi.");
        }
        catch (UserFacingException ex)
        {
            _log.Error("Kullanıcıya gösterilen hata: " + ex.Message, ex.InnerException);
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _log.Error("Beklenmeyen hata", ex);
            ErrorMessage = Strings.UnexpectedError;
        }
        finally
        {
            IsBusy = false;
            _operationCts.Dispose();
            _operationCts = null;
        }
    }

    private IProgress<TaskProgress> CreateProgress() => new Progress<TaskProgress>(p =>
    {
        ProgressText = p.Text;
        ProgressIndeterminate = p.Percent is null;
        // ffmpeg zaman zaman geriye dönük değer bildirir; çubuk geri gitmesin.
        if (p.Percent is { } percent) ProgressValue = Math.Max(ProgressValue, percent);
    });

    [RelayCommand]
    private void Cancel() => _operationCts?.Cancel();

    /// <summary>Pencere kapanırken sürmekte olan işi iptal edip bitmesini bekler.</summary>
    public async Task CancelAndWaitAsync()
    {
        _operationCts?.Cancel();
        await _currentOperation;
    }

    private void ShowInfo(string message)
    {
        InfoMessage = message;
        _infoTimer.Stop();
        _infoTimer.Start();
    }

    [RelayCommand]
    private void ShowDetails() => _ui.OpenFile(_log.CurrentFile);

    [RelayCommand]
    private void DismissError() => ErrorMessage = null;

    // ---- Açılış ----

    public void Initialize()
    {
        CheckTools();
        if (Step == Step.Clip) LoadResumeCandidate();
    }

    // ---- Araç kontrolü ----

    public ObservableCollection<string> MissingTools { get; } = [];
    public string ToolsFolder => AppPaths.ToolsDir;

    [RelayCommand]
    private void CheckTools()
    {
        MissingTools.Clear();
        foreach (var tool in _tools.FindMissing()) MissingTools.Add(ToolLocator.MissingMessage(tool));

        if (MissingTools.Count > 0) Step = Step.Tools;
        else if (Step == Step.Tools) Step = Step.Clip;
        else OnStepChanged(Step);
    }

    [RelayCommand]
    private void OpenToolsFolder()
    {
        Directory.CreateDirectory(AppPaths.ToolsDir);
        _ui.OpenFolder(AppPaths.ToolsDir);
    }

    // ---- Menü ----

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void OpenSettings()
    {
        var oldHeight = _settings.Current.ForegroundHeight;
        if (_ui.ShowSettings() && IsFrameStep && oldHeight != _settings.Current.ForegroundHeight)
            ApplyForegroundHeight(_settings.Current.ForegroundHeight);
    }

    [RelayCommand]
    private void CopyGeminiPrompt()
    {
        var text = GeminiPrompt.ExtractInstructions(UiService.ReadGeminiPromptFile(), _settings.Current.FixedTags);
        ShowInfo(_ui.TrySetClipboard(text) ? Strings.GeminiPromptCopied : Strings.ClipboardFailed);
    }

    [RelayCommand]
    private void CopySuggestionQuestion()
    {
        var text = GeminiPrompt.ExtractSuggestionQuestion(UiService.ReadGeminiPromptFile());
        ShowInfo(_ui.TrySetClipboard(text) ? Strings.GeminiPromptCopied : Strings.ClipboardFailed);
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private async Task OpenExistingFolder()
    {
        var folder = _ui.PickFolder(Strings.LoadFolderTitle, _settings.Current.EffectiveOutputRoot);
        if (folder is null) return;
        await LoadClipAsync(folder);
    }

    private async Task LoadClipAsync(string folder)
    {
        Clip clip;
        try
        {
            clip = _folders.Load(folder);
        }
        catch (UserFacingException ex)
        {
            ErrorMessage = ex.Message;
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("Klasör yüklenemedi: " + folder, ex);
            ErrorMessage = Strings.LoadFolderFailed;
            return;
        }

        _log.Info("Kesit yüklendi: " + folder);
        ErrorMessage = null;
        ResumeName = null;
        SetCurrentClip(clip);
        LinkText = clip.State.Link;

        if (clip.HasVertical) EnterTextStep();
        else await EnterFrameStepAsync();
    }

    private void SetCurrentClip(Clip clip)
    {
        _clip = clip;
        var settings = _settings.Current.Clone();
        settings.LastClipFolder = clip.Folder;
        _settings.Save(settings);
    }

    private void TrySaveClipState()
    {
        if (_clip is null) return;
        try { _folders.SaveState(_clip); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("kesit.json yazılamadı.", ex);
        }
    }
}
