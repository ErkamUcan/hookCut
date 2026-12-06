using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

/// <summary>Adım 1: link + zaman aralığı + indirme.</summary>
public sealed partial class MainViewModel
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LinkError))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private string _linkText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TimeError))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private string _startText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TimeError))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private string _endText = "";

    public string? LinkError =>
        string.IsNullOrWhiteSpace(LinkText) || YouTubeLink.TryNormalize(LinkText, out _) ? null : Strings.LinkInvalid;

    public string? TimeError
    {
        get
        {
            var startOk = TimeParser.TryParse(StartText, out var start);
            var endOk = TimeParser.TryParse(EndText, out var end);
            if ((!startOk && !string.IsNullOrWhiteSpace(StartText)) || (!endOk && !string.IsNullOrWhiteSpace(EndText)))
                return Strings.TimeInvalid;
            if (startOk && endOk && end <= start) return Strings.EndBeforeStart;
            return null;
        }
    }

    partial void OnStartTextChanged(string value)
    {
        // "13:39-14:39" yapıştırılırsa iki kutuya böl.
        if (TimeParser.TrySplitRange(value, out var start, out var end))
        {
            StartText = start;
            EndText = end;
        }
    }

    // ---- Bilgisayardan video ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLocalVideo), nameof(LocalVideoName), nameof(PrimaryActionText), nameof(TimeHintText), nameof(Step1TitleText))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private string? _localVideoPath;

    public bool IsLocalVideo => LocalVideoPath is not null;
    public string LocalVideoName => Path.GetFileName(LocalVideoPath ?? "");
    public string PrimaryActionText => IsLocalVideo ? Strings.CutButton : Strings.DownloadButton;
    public string Step1TitleText => IsLocalVideo ? Strings.Step1LocalTitle : Strings.Step1Title;
    public string TimeHintText => IsLocalVideo ? Strings.LocalTimeHint : Strings.TimeHint;

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void PickLocalVideo()
    {
        var initial = LocalVideoPath is not null ? Path.GetDirectoryName(LocalVideoPath)
            : Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
        var file = _ui.PickVideoFile(initial);
        if (file is null) return;
        if (file != LocalVideoPath) StartText = EndText = "";
        LocalVideoPath = file;
        ErrorMessage = null;
    }

    [RelayCommand]
    private void ClearLocalVideo() => LocalVideoPath = null;

    // ---- İndir / Kesiti al ----

    private bool CanDownload()
    {
        if (!IsIdle) return false;
        var startOk = TimeParser.TryParse(StartText, out var start);
        var endOk = TimeParser.TryParse(EndText, out var end);
        if (IsLocalVideo)
        {
            // Yerel videoda kutular boş bırakılabilir (baştan / sona kadar).
            var startEmpty = string.IsNullOrWhiteSpace(StartText);
            var endEmpty = string.IsNullOrWhiteSpace(EndText);
            return (startOk || startEmpty) && (endOk || endEmpty) && !(startOk && endOk && end <= start);
        }
        return YouTubeLink.TryNormalize(LinkText, out _) && startOk && endOk && end > start;
    }

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task Download()
    {
        // Önizleme indirmesi asıl indirmeyle bant genişliği için yarışmasın; Adım 1'e dönülünce kaldığı yerden başlar.
        CancelPreviewLoad();
        PreviewStatus = null;
        await RunOperationAsync(ct => IsLocalVideo ? CutLocalAsync(LocalVideoPath!, ct) : DownloadFromYouTubeAsync(ct));
        if (Step == Step.Clip) EnsurePreview();
    }

    private async Task DownloadFromYouTubeAsync(CancellationToken ct)
    {
        YouTubeLink.TryNormalize(LinkText, out var url);
        TimeParser.TryParse(StartText, out var start);
        TimeParser.TryParse(EndText, out var end);

        var code = Clip.BuildCode(start, end);
        var folder = _folders.CreateFolder(_settings.Current.EffectiveOutputRoot, code);
        string file;
        try
        {
            file = await _download.DownloadAsync(new DownloadRequest(url, start, end, folder, code), CreateProgress(), ct);
        }
        catch (OperationCanceledException)
        {
            _folders.DeleteFolder(folder);
            ShowInfo(Strings.DownloadCanceled);
            throw;
        }
        catch
        {
            _folders.DeleteFolder(folder);
            throw;
        }

        await OpenNewClipAsync(folder, file, new ClipState
        {
            Link = url,
            Start = TimeParser.Format(start),
            End = TimeParser.Format(end),
            Code = code,
        }, ct);
    }

    private async Task CutLocalAsync(string source, CancellationToken ct)
    {
        if (!File.Exists(source)) throw new UserFacingException(Strings.LocalVideoMissing);

        CreateProgress().Report(new(null, Strings.LocalProbing));
        var info = await _probe.ProbeAsync(source, ct);

        TimeSpan? requestedStart = TimeParser.TryParse(StartText, out var s) ? s : null;
        TimeSpan? requestedEnd = TimeParser.TryParse(EndText, out var e) ? e : null;
        var error = LocalCutRange.Resolve(requestedStart, requestedEnd, info.Duration, out var start, out var end, out var toSourceEnd);
        if (error is not null) throw new UserFacingException(error);

        var code = Clip.BuildCode(start, end);
        var folder = _folders.CreateFolder(_settings.Current.EffectiveOutputRoot, code);
        string file;
        try
        {
            file = await _localCut.CutAsync(new LocalCutRequest(source, start, end, toSourceEnd, folder, code), CreateProgress(), ct);
        }
        catch (OperationCanceledException)
        {
            _folders.DeleteFolder(folder);
            ShowInfo(Strings.LocalCutCanceled);
            throw;
        }
        catch
        {
            _folders.DeleteFolder(folder);
            throw;
        }

        await OpenNewClipAsync(folder, file, new ClipState
        {
            SourceFile = source,
            Start = TimeParser.Format(start),
            End = TimeParser.Format(end),
            Code = code,
        }, ct);
    }

    private async Task OpenNewClipAsync(string folder, string file, ClipState state, CancellationToken ct)
    {
        state.HorizontalFile = Path.GetFileName(file);
        var clip = new Clip(folder, state);
        _folders.SaveState(clip);
        SetCurrentClip(clip);
        _clipDownloadedThisSession = true;
        ResumeName = null;

        await PrepareFrameStepAsync(ct);
    }

    // ---- Yarım kalan kesite devam ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ResumeText))]
    private string? _resumeName;

    private string? _resumeFolder;

    public string ResumeText => string.Format(Strings.ResumeText, ResumeName);

    private void LoadResumeCandidate()
    {
        var folder = _settings.Current.LastClipFolder;
        if (folder is null || !Directory.Exists(folder)) return;
        try
        {
            var clip = _folders.Load(folder);
            if (clip.HasText || clip.State.Finished) return;
            _resumeFolder = folder;
            ResumeName = Path.GetFileName(folder);
        }
        catch (Exception ex)
        {
            _log.Error("Yarım kalan kesit okunamadı: " + folder, ex);
        }
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private async Task Resume()
    {
        if (_resumeFolder is not null) await LoadClipAsync(_resumeFolder);
    }

    [RelayCommand]
    private void DismissResume() => ResumeName = null;
}
