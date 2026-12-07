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
using Kesitci.Core.Subtitles;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

public enum Step { Tools, Clip, Frame, Look, Text, Done }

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
    private readonly ILocalCutService _localCut;
    private readonly IMediaProbe _probe;
    private readonly IVerticalRenderService _render;
    private readonly IClipFolderService _folders;
    private readonly IToolInstaller _installer;
    private readonly ITranscriptionService _transcriber;
    private readonly SubtitleTerms _terms;
    private readonly UiService _ui;
    private readonly DispatcherTimer _infoTimer = new() { Interval = TimeSpan.FromSeconds(5) };

    private CancellationTokenSource? _operationCts;
    private Task _currentOperation = Task.CompletedTask;
    private Clip? _clip;

    public MainViewModel(IAppLog log, SettingsService settings, IToolLocator tools, IDownloadService download,
        ILocalCutService localCut, IMediaProbe probe, IVerticalRenderService render, IClipFolderService folders,
        IToolInstaller installer, ITranscriptionService transcriber, SubtitleTerms terms, UiService ui)
    {
        _log = log;
        _settings = settings;
        _tools = tools;
        _download = download;
        _localCut = localCut;
        _probe = probe;
        _render = render;
        _folders = folders;
        _installer = installer;
        _transcriber = transcriber;
        _terms = terms;
        _ui = ui;
        _infoTimer.Tick += (_, _) => { InfoMessage = null; _infoTimer.Stop(); };
    }

    public ObservableCollection<StepItem> Steps { get; } =
        [new(1, Strings.StepClip), new(2, Strings.StepFrame), new(3, Strings.StepLook), new(4, Strings.StepText)];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsToolsStep), nameof(IsClipStep), nameof(IsFrameStep), nameof(IsLookStep), nameof(IsTextStep), nameof(IsDoneStep), nameof(ShowStepBar))]
    private Step _step = Step.Clip;

    public bool IsToolsStep => Step == Step.Tools;
    public bool IsClipStep => Step == Step.Clip;
    public bool IsFrameStep => Step == Step.Frame;
    public bool IsLookStep => Step == Step.Look;
    public bool IsTextStep => Step == Step.Text;
    public bool IsDoneStep => Step == Step.Done;
    public bool ShowStepBar => Step != Step.Tools;

    partial void OnStepChanged(Step value)
    {
        var index = value switch { Step.Clip => 1, Step.Frame => 2, Step.Look => 3, Step.Text => 4, Step.Done => 5, _ => 0 };
        foreach (var item in Steps)
        {
            item.IsActive = item.Number == index;
            item.IsDone = item.Number < index;
        }
        if (value == Step.Clip) EnsurePreview();
        if (value != Step.Look) StopPlayback();
    }

    // ---- Uzun işlem durumu ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand), nameof(RenderCommand), nameof(SaveCommand), nameof(OpenExistingFolderCommand),
        nameof(ResumeCommand), nameof(BackToFrameCommand), nameof(OpenSettingsCommand), nameof(InstallToolsCommand),
        nameof(CheckToolsCommand), nameof(BackToClipCommand), nameof(PickLocalVideoCommand), nameof(TranscribeCommand),
        nameof(RetranscribeCommand), nameof(ContinueToLookCommand), nameof(BackToFrameFromLookCommand),
        nameof(FinishWithoutTextCommand), nameof(ImportSubtitleFileCommand), nameof(ImportYoutubeSubtitlesCommand))]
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
        // Belirsiz bir ara adım (ör. bir sonraki araca geçiş) çubuğu sıfırlar.
        if (p.Percent is { } percent) ProgressValue = Math.Max(ProgressValue, percent);
        else ProgressValue = 0;
    });

    [RelayCommand]
    private void Cancel() => _operationCts?.Cancel();

    /// <summary>Pencere kapanırken sürmekte olan işi iptal edip bitmesini bekler.</summary>
    public async Task CancelAndWaitAsync()
    {
        _operationCts?.Cancel();
        await _currentOperation;
        await CancelPreviewAndWaitAsync();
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

    private IReadOnlyList<Tool> _missingTools = [];

    [ObservableProperty] private string _installToolsText = "";

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void CheckTools()
    {
        _missingTools = _tools.FindMissing();
        MissingTools.Clear();
        foreach (var tool in _missingTools) MissingTools.Add(ToolLocator.MissingMessage(tool));
        InstallToolsText = string.Format(Strings.ToolsInstallButton, _installer.ApproximateSizeMb(_missingTools));

        if (MissingTools.Count > 0) Step = Step.Tools;
        else if (Step == Step.Tools) Step = Step.Clip;
        else OnStepChanged(Step);
    }

    /// <summary>Kullanıcı araç ekranında "Araçları indir"e bastığında eksik olanları kurar.</summary>
    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task InstallTools() => RunOperationAsync(async ct =>
    {
        await _installer.InstallAsync(_missingTools, CreateProgress(), ct);
        CheckTools();
        if (Step != Step.Tools)
        {
            ShowInfo(Strings.ToolsInstalled);
            LoadResumeCandidate();
        }
    });

    /// <summary>Ayarlar → Araçları güncelle: sık değişen yt-dlp ve deno'yu (ve eksikse ffmpeg'i) yeniden indirir.</summary>
    private Task UpdateTools() => RunOperationAsync(async ct =>
    {
        var tools = UpdatableTools(_tools.FindMissing());
        await _installer.InstallAsync(tools, CreateProgress(), ct);
        CheckTools();
        ShowInfo(Strings.ToolsUpdated);
    });

    public static IReadOnlyCollection<Tool> UpdatableTools(IEnumerable<Tool> missing) =>
        missing.Concat([Tool.YtDlp, Tool.Deno]).Distinct().ToList();

    [RelayCommand]
    private void OpenToolsFolder()
    {
        Directory.CreateDirectory(AppPaths.ToolsDir);
        _ui.OpenFolder(AppPaths.ToolsDir);
    }

    // ---- Menü ----

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private async Task OpenSettings()
    {
        var oldHeight = _settings.Current.ForegroundHeight;
        var result = _ui.ShowSettings(_installer.ApproximateSizeMb(UpdatableTools(_tools.FindMissing())),
            _transcriber.IsModelInstalled, _transcriber.ModelSizeMb);
        if (result == SettingsResult.Cancelled) return;
        if (result == SettingsResult.Restart)
        {
            // Yeni dil açılışta uygulanır: uygulamanın yeni bir kopyasını başlatıp bu pencereyi kapat.
            _ui.Restart();
            return;
        }

        if (IsFrameStep && oldHeight != _settings.Current.ForegroundHeight)
            ApplyForegroundHeight(_settings.Current.ForegroundHeight);
        if (result == SettingsResult.UpdateTools) await UpdateTools();
        if (result == SettingsResult.DownloadModel)
            await RunOperationAsync(async ct =>
            {
                await _transcriber.InstallModelAsync(CreateProgress(), ct);
                ShowInfo(Strings.ModelInstalled);
            });
    }

    [RelayCommand]
    private void OpenAbout() => _ui.ShowAbout();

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
        _clipDownloadedThisSession = false;
        LinkText = clip.State.Link;
        LocalVideoPath = clip.State.SourceFile;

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
