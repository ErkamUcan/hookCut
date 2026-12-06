using System.IO;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Text;

namespace Kesitci.App.ViewModels;

public enum PreviewBoundary { Start, End }

/// <summary>
/// Adım 1'deki kesit önizlemesi: yerel videoda videonun kendisi, YouTube'da arka planda indirilen ses oynatılır.
/// Oynatıcının kendisi görünümde (MediaElement); burada yalnızca kaynak ve −/+ mantığı var.
/// </summary>
public sealed partial class MainViewModel
{
    /// <summary>Kaynak (link ya da dosya yolu) → oynatılacak dosya. Aynı oturumda aynı video tekrar indirilmez.</summary>
    private readonly Dictionary<string, string> _previewFiles = [];
    private DispatcherTimer? _previewDebounce;
    private CancellationTokenSource? _previewCts;
    private Task _previewTask = Task.CompletedTask;
    private string? _previewKey;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPreviewMedia))]
    private Uri? _previewMediaUri;

    [ObservableProperty] private bool _previewIsAudioOnly;
    [ObservableProperty] private string? _previewThumbnailUrl;
    [ObservableProperty] private string? _previewStatus;
    [ObservableProperty] private bool _previewFailed;
    [ObservableProperty] private bool _hasPreviewSource;

    public bool HasPreviewMedia => PreviewMediaUri is not null;

    /// <summary>Görünüm bu olayla ilgili sınırı (başlangıçtan 3 sn / bitişe kadar son 3 sn) çalar.</summary>
    public event Action<PreviewBoundary>? PreviewBoundaryRequested;

    partial void OnLinkTextChanged(string value) => EnsurePreview();
    partial void OnLocalVideoPathChanged(string? value) => EnsurePreview();

    // ---- −/+ ----

    [RelayCommand]
    private void AdjustStart(string delta) => AdjustStartBy(int.Parse(delta));

    [RelayCommand]
    private void AdjustEnd(string delta) => AdjustEndBy(int.Parse(delta));

    public void AdjustStartBy(int seconds)
    {
        StartText = TimeParser.Shift(StartText, seconds);
        PreviewBoundaryRequested?.Invoke(PreviewBoundary.Start);
    }

    public void AdjustEndBy(int seconds)
    {
        EndText = TimeParser.Shift(EndText, seconds);
        PreviewBoundaryRequested?.Invoke(PreviewBoundary.End);
    }

    [RelayCommand]
    private void PlayStart() => PreviewBoundaryRequested?.Invoke(PreviewBoundary.Start);

    [RelayCommand]
    private void PlayEnd() => PreviewBoundaryRequested?.Invoke(PreviewBoundary.End);

    public void SetStartFromPlayer(TimeSpan position) => StartText = TimeParser.Format(position);
    public void SetEndFromPlayer(TimeSpan position) => EndText = TimeParser.Format(position);

    /// <summary>Oynatıcının çalacağı aralık; boş başlangıç videonun başı, boş bitiş başlangıçtan 3 sn sonrası sayılır.</summary>
    public (TimeSpan From, TimeSpan To) GetBoundaryRange(PreviewBoundary boundary)
    {
        var span = TimeSpan.FromSeconds(3);
        TimeParser.TryParse(StartText, out var start);
        if (boundary == PreviewBoundary.Start) return (start, start + span);

        if (!TimeParser.TryParse(EndText, out var end)) end = start + span;
        var from = end - span < start ? start : end - span;
        return (from < TimeSpan.Zero ? TimeSpan.Zero : from, end);
    }

    // ---- Kaynak ----

    private void EnsurePreview()
    {
        // Önizleme yalnızca Adım 1'de; klasör yüklenirken link değişince boşuna ses indirilmesin.
        if (Step != Step.Clip) return;

        if (IsLocalVideo)
        {
            HasPreviewSource = true;
            var path = LocalVideoPath!;
            if (_previewKey == path) return;
            CancelPreviewLoad();
            _previewKey = path;
            PreviewThumbnailUrl = null;
            PreviewStatus = null;
            PreviewFailed = false;
            if (_previewFiles.TryGetValue(path, out var audio)) ShowPreviewFile(audio, audioOnly: true);
            else ShowPreviewFile(path, audioOnly: false);
            return;
        }

        if (!YouTubeLink.TryNormalize(LinkText, out var url))
        {
            CancelPreviewLoad();
            _previewKey = null;
            HasPreviewSource = false;
            PreviewMediaUri = null;
            PreviewStatus = null;
            PreviewFailed = false;
            return;
        }

        HasPreviewSource = true;
        if (_previewKey == url) return;
        CancelPreviewLoad();
        _previewKey = url;
        PreviewMediaUri = null;
        PreviewFailed = false;
        PreviewThumbnailUrl = $"https://i.ytimg.com/vi/{url[(url.IndexOf("v=", StringComparison.Ordinal) + 2)..]}/hqdefault.jpg";

        if (_previewFiles.TryGetValue(url, out var file))
        {
            PreviewStatus = null;
            ShowPreviewFile(file, audioOnly: true);
            return;
        }

        // Link yazılırken/yapıştırılırken art arda indirme başlatmamak için kısa bir bekleme.
        PreviewStatus = string.Format(Strings.PreviewAudioLoading, 0);
        _previewDebounce ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
        _previewDebounce.Tick -= OnPreviewDebounce;
        _previewDebounce.Tick += OnPreviewDebounce;
        _previewDebounce.Start();
    }

    private void OnPreviewDebounce(object? sender, EventArgs e)
    {
        _previewDebounce!.Stop();
        if (Step == Step.Clip && _previewKey is { } url && !IsLocalVideo && !_previewFiles.ContainsKey(url))
            StartPreviewLoad(url, ct => _download.DownloadPreviewAudioAsync(url, Path.ChangeExtension(TempFiles.NewPath(".m4a"), null),
                new Progress<double>(p => { if (_previewKey == url) PreviewStatus = string.Format(Strings.PreviewAudioLoading, (int)p); }), ct));
    }

    /// <summary>Oynatıcı yerel videoyu açamadıysa (desteklenmeyen biçim) sesini çıkarıp onu oynatır.</summary>
    public void OnPreviewPlaybackFailed()
    {
        if (IsLocalVideo && !PreviewIsAudioOnly && LocalVideoPath is { } path)
        {
            _log.Info("Oynatıcı videoyu açamadı, önizleme için ses çıkarılıyor: " + path);
            PreviewMediaUri = null;
            PreviewStatus = Strings.PreviewLoading;
            StartPreviewLoad(path, async ct =>
            {
                var output = TempFiles.NewPath(".m4a");
                await _localCut.ExtractPreviewAudioAsync(path, output, ct);
                return output;
            });
            return;
        }

        _log.Error("Önizleme oynatılamadı: " + PreviewMediaUri);
        PreviewMediaUri = null;
        PreviewStatus = Strings.PreviewAudioFailed;
        PreviewFailed = true;
    }

    [RelayCommand]
    private void RetryPreview()
    {
        _previewKey = null;
        EnsurePreview();
    }

    private void StartPreviewLoad(string key, Func<CancellationToken, Task<string>> load)
    {
        CancelPreviewLoad(forgetKey: false);
        var cts = new CancellationTokenSource();
        _previewCts = cts;
        _previewTask = Run();

        async Task Run()
        {
            try
            {
                var file = await load(cts.Token);
                _previewFiles[key] = file;
                if (_previewKey != key) return;
                PreviewStatus = null;
                ShowPreviewFile(file, audioOnly: true);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                if (ex is not UserFacingException) _log.Error("Önizleme hazırlanamadı.", ex);
                if (_previewKey != key) return;
                PreviewStatus = Strings.PreviewAudioFailed;
                PreviewFailed = true;
            }
            finally
            {
                if (_previewCts == cts) _previewCts = null;
                cts.Dispose();
            }
        }
    }

    private void ShowPreviewFile(string file, bool audioOnly)
    {
        PreviewIsAudioOnly = audioOnly;
        PreviewMediaUri = new Uri(file);
    }

    /// <summary>İndirme başlarken ya da kaynak değişince yarım kalan önizleme indirmesini durdurur.</summary>
    private void CancelPreviewLoad(bool forgetKey = true)
    {
        _previewDebounce?.Stop();
        if (_previewCts is null) return;
        _previewCts.Cancel();
        _previewCts = null;
        // Bir sonraki EnsurePreview aynı kaynak için yeniden başlatabilsin.
        if (forgetKey && _previewKey is { } key && !_previewFiles.ContainsKey(key)) _previewKey = null;
    }

    private Task CancelPreviewAndWaitAsync()
    {
        CancelPreviewLoad();
        return _previewTask;
    }
}
