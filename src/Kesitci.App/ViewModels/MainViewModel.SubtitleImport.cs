using System.IO;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Subtitles;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

/// <summary>
/// Altyazı sekmesi: otomatik yazıya dökmeye ek olarak hazır altyazı kullanma — bilgisayardaki .srt/.vtt/.ass dosyası
/// ya da YouTube videosunun altyazısı. Gelen satırlar aynı düzenleme ekranına düşer.
/// </summary>
public sealed partial class MainViewModel
{
    /// <summary>YouTube'dan alınabilir mi: kesit bir linkten indirildiyse ve başlangıç dakikası biliniyorsa.</summary>
    public bool CanUseYoutubeSubtitles =>
        _clip is { } clip && clip.State.Link.Trim().Length > 0 && clip.State.SourceFile is null;

    private double ClipStartSeconds =>
        _clip is { } clip && TimeParser.TryParse(clip.State.Start, out var start) ? start.TotalSeconds : 0;

    /// <summary>Mevcut satırlar varsa değiştirmeden önce sorar.</summary>
    private bool ConfirmReplaceSubtitles() =>
        _subtitles is null || _subtitles.Lines.Count == 0 || _ui.Confirm(Strings.SubtitleReplaceQuestion);

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void ImportSubtitleFile()
    {
        if (_clip is null || !ConfirmReplaceSubtitles()) return;
        var file = _ui.PickSubtitleFile();
        if (file is null) return;

        SubtitleImportResult result;
        try
        {
            result = SubtitleImport.Import(SubtitleImport.ReadText(file), ClipStartSeconds, LookDuration, _terms.LoadCorrections());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or OverflowException)
        {
            _log.Error("Altyazı dosyası okunamadı: " + file, ex);
            ErrorMessage = Strings.SubtitleImportFailed;
            return;
        }
        ApplyImported(result, result.EstimatedTimes ? Strings.SubtitleImported : Strings.SubtitleImportedTimed);
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task ImportYoutubeSubtitles()
    {
        if (_clip is not { } clip || !CanUseYoutubeSubtitles || !ConfirmReplaceSubtitles()) return Task.CompletedTask;
        var language = _settings.Current.SubtitleLanguage is "tr" or "ar" or "en" ? _settings.Current.SubtitleLanguage : "tr";
        var hasStart = TimeParser.TryParse(clip.State.Start, out _);

        return RunOperationAsync(async ct =>
        {
            CreateProgress().Report(new TaskProgress(null, Strings.YoutubeSubsDownloading));
            var basePath = TempFiles.NewPath("");
            var file = await _download.DownloadSubtitlesAsync(clip.State.Link, language, basePath, automatic: false, ct);
            var automatic = false;
            if (file is null)
            {
                if (!_ui.Confirm(Strings.YoutubeNoManualSubs)) return;
                file = await _download.DownloadSubtitlesAsync(clip.State.Link, language, basePath, automatic: true, ct);
                automatic = true;
            }
            if (file is null)
            {
                ErrorMessage = Strings.YoutubeNoSubs;
                return;
            }

            try
            {
                // YouTube altyazısı her zaman videonun tamamına aittir: kesitin aralığı alınır.
                var result = SubtitleImport.Import(SubtitleImport.ReadText(file), ClipStartSeconds, LookDuration,
                    _terms.LoadCorrections(), wholeSource: hasStart);
                ApplyImported(result, automatic ? Strings.YoutubeAutoImported
                    : result.EstimatedTimes ? Strings.SubtitleImported : Strings.SubtitleImportedTimed);
            }
            finally
            {
                try { File.Delete(file); }
                catch (IOException) { }
            }
        });
    }

    private void ApplyImported(SubtitleImportResult result, string message)
    {
        if (result.Document.Lines.Count == 0)
        {
            ErrorMessage = Strings.SubtitleImportEmpty;
            return;
        }
        SetDocument(result.Document);
        SaveSubtitles();
        SubtitlesEnabled = true;
        LookPreviewSeconds = Math.Min(result.Document.Lines[0].Start + 0.3, LookDuration);
        ScheduleLookUpdate();
        ShowInfo(string.Format(message, result.Document.Lines.Count) + (result.TrimmedToClip ? " " + Strings.SubtitleImportedTrimmed : ""));
    }
}
