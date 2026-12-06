using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.Core;
using Kesitci.Core.Clips;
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

    private bool CanDownload() =>
        IsIdle &&
        YouTubeLink.TryNormalize(LinkText, out _) &&
        TimeParser.TryParse(StartText, out var start) &&
        TimeParser.TryParse(EndText, out var end) &&
        end > start;

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private Task Download() => RunOperationAsync(async ct =>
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

        var clip = new Clip(folder, new ClipState
        {
            Link = url,
            Start = TimeParser.Format(start),
            End = TimeParser.Format(end),
            Code = code,
            HorizontalFile = Path.GetFileName(file),
        });
        _folders.SaveState(clip);
        SetCurrentClip(clip);
        _clipDownloadedThisSession = true;
        ResumeName = null;

        await PrepareFrameStepAsync(ct);
    });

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
            if (clip.HasText) return;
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
