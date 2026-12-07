using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

/// <summary>Adım 3 (Gemini metni, kaydetme) ve bitiş ekranı.</summary>
public sealed partial class MainViewModel
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasGeminiText))]
    private string _geminiText = "";

    [ObservableProperty] private string? _newNamePreview;
    [ObservableProperty] private string? _geminiError;
    [ObservableProperty] private string? _geminiWarning;
    [ObservableProperty] private string _clipMinutes = "";

    public bool HasGeminiText => GeminiText.Length > 0;

    private GeminiParseResult? _parsed;

    private void EnterTextStep()
    {
        var clip = _clip!;
        ClipMinutes = clip.MinutesText.Trim('-');
        GeminiText = clip.HasText ? ReadTextOrEmpty(clip.TextPath!) : "";
        Step = Step.Text;
    }

    private string ReadTextOrEmpty(string path)
    {
        try { return File.ReadAllText(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("Metin okunamadı: " + path, ex);
            return "";
        }
    }

    partial void OnGeminiTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            _parsed = null;
            NewNamePreview = GeminiError = GeminiWarning = null;
        }
        else
        {
            _parsed = GeminiTextParser.Parse(value, _clip?.State.Code);
            NewNamePreview = _parsed.IsValid ? string.Format(Strings.NewNamePreview, _parsed.FileName) : null;
            GeminiError = _parsed.Error;
            GeminiWarning = _parsed.Warning;
        }
        SaveCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void CopyMinutes()
    {
        if (ClipMinutes.Length == 0) return;
        ShowInfo(_ui.TrySetClipboard(ClipMinutes) ? Strings.Copied : Strings.ClipboardFailed);
    }

    [RelayCommand]
    private void PasteFromClipboard()
    {
        var text = _ui.GetClipboardText();
        if (string.IsNullOrWhiteSpace(text)) ShowInfo(Strings.ClipboardEmpty);
        else GeminiText = text;
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task BackToFrame() => EnterFrameStepAsync();

    private bool CanSave() => IsIdle && _parsed is { IsValid: true };

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
    {
        var clip = _clip!;
        ErrorMessage = null;
        try
        {
            var result = _folders.SaveText(clip, _parsed!.FileName!, GeminiText,
                name => _ui.Confirm(string.Format(Strings.TxtOverwriteQuestion, name)));
            if (!result.Saved) return;

            SetCurrentClip(clip);
            if (result.Warning is not null)
            {
                ErrorMessage = result.Warning;
                return;
            }
        }
        catch (UserFacingException ex)
        {
            ErrorMessage = ex.Message;
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("Kaydetme başarısız.", ex);
            ErrorMessage = Strings.SaveFailed;
            return;
        }

        EnterDone(clip);
    }

    /// <summary>Metin adımı isteğe bağlı: klasör kod adıyla kalır.</summary>
    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void FinishWithoutText() => EnterDone(_clip!);

    private void EnterDone(Clip clip)
    {
        clip.State.Finished = true;
        TrySaveClipState();
        DoneFolderName = Path.GetFileName(clip.Folder);
        CongratsText = Strings.Congrats[Random.Shared.Next(Strings.Congrats.Length)];
        Step = Step.Done;
    }

    // ---- Bitiş ekranı ----

    [ObservableProperty] private string _congratsText = "";
    [ObservableProperty] private string _doneFolderName = "";

    [RelayCommand]
    private void NewClip() => StartNewClip(keepLink: false);

    [RelayCommand]
    private void SameVideo() => StartNewClip(keepLink: true);

    private void StartNewClip(bool keepLink)
    {
        _clip = null;
        DiscardPreviewProxy();
        _sourceInfo = null;
        FrameImage = null;
        GeminiText = "";
        if (!keepLink)
        {
            LinkText = "";
            LocalVideoPath = null;
        }
        StartText = EndText = "";
        ErrorMessage = null;
        Step = Step.Clip;
    }

    [RelayCommand]
    private void OpenClipFolder()
    {
        if (_clip is not null && Directory.Exists(_clip.Folder)) _ui.OpenFolder(_clip.Folder);
    }
}
