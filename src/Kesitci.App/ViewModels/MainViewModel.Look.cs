using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;
using Kesitci.Core.Subtitles;

namespace Kesitci.App.ViewModels;

/// <summary>
/// Adım 3 "Görünüm": altyazı (yazıya dökme, satır düzenleme, stil) ve dikey videonun üretimi.
/// Önizleme karesi, sonucu üreten aynı ffmpeg filtresiyle çizilir; ekranda görülen videoda birebir çıkar.
/// </summary>
public sealed partial class MainViewModel
{
    private SubtitleDocument? _subtitles;
    private DispatcherTimer? _lookTimer;
    private bool _subtitlesDirty;
    private bool _loadingStyle;
    private CancellationTokenSource? _lookPreviewCts;

    public IReadOnlyList<SubtitleFont> SubtitleFontList => SubtitleFonts.All;
    public IReadOnlyList<SubtitlePreset> SubtitlePresetList => SubtitlePresets.All;
    /// <summary>Vurgu rengi seçenekleri; seçili olan işaretli görünür.</summary>
    public IReadOnlyList<ColorChoice> HighlightChoices { get; } =
        SubtitleColors.Highlights.Select(c => new ColorChoice(c.Name, c.Hex)).ToList();

    public ObservableCollection<SubtitleLineViewModel> SubtitleLines { get; } = [];

    [ObservableProperty] private bool _subtitlesEnabled;
    [ObservableProperty] private bool _hasSubtitleDocument;
    [ObservableProperty] private SubtitleLineViewModel? _selectedSubtitleLine;

    [ObservableProperty] private BitmapSource? _lookPreviewImage;
    [ObservableProperty] private double _lookDuration = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LookPreviewTimeText))]
    private double _lookPreviewSeconds;

    public string LookPreviewTimeText =>
        $"{SubtitleDocument.FormatTime(LookPreviewSeconds)} / {SubtitleDocument.FormatTime(LookDuration)}";

    public string TranscribeHintText => string.Format(Strings.TranscribeHint, _transcriber.ModelSizeMb);

    // ---- Stil (kanal şablonu) ----

    [ObservableProperty] private string _subtitleFontKey = "montserrat";
    [ObservableProperty] private int _subtitleSize = 80;
    [ObservableProperty] private int _subtitlePosition = 560;
    [ObservableProperty] private string _subtitleHighlightColor = "#FFD400";
    [ObservableProperty] private bool _subtitleHighlightWord = true;
    [ObservableProperty] private bool _subtitleUppercase;
    [ObservableProperty] private bool _subtitleBox;

    public int SubtitleMinSize => SubtitleStyle.MinSize;
    public int SubtitleMaxSize => SubtitleStyle.MaxSize;
    public int SubtitleMinPosition => SubtitleStyle.MinPosition;
    public int SubtitleMaxPosition => SubtitleStyle.MaxPosition;

    private SubtitleStyle CurrentStyle => new()
    {
        Preset = _settings.Current.SubtitleStyle.Preset,
        Font = SubtitleFontKey,
        Size = SubtitleSize,
        Position = SubtitlePosition,
        TextColor = _settings.Current.SubtitleStyle.TextColor,
        HighlightColor = SubtitleHighlightColor,
        HighlightCurrentWord = SubtitleHighlightWord,
        Uppercase = SubtitleUppercase,
        Box = SubtitleBox,
    };

    private void LoadStyle(SubtitleStyle style)
    {
        style = style.Normalized();
        _loadingStyle = true;
        SubtitleFontKey = style.Font;
        SubtitleSize = style.Size;
        SubtitlePosition = style.Position;
        SubtitleHighlightColor = style.HighlightColor;
        SubtitleHighlightWord = style.HighlightCurrentWord;
        SubtitleUppercase = style.Uppercase;
        SubtitleBox = style.Box;
        foreach (var choice in HighlightChoices) choice.IsSelected = choice.Hex == style.HighlightColor;
        _loadingStyle = false;
    }

    partial void OnSubtitleFontKeyChanged(string value) => OnStyleChanged();
    partial void OnSubtitleSizeChanged(int value) => OnStyleChanged();
    partial void OnSubtitlePositionChanged(int value) => OnStyleChanged();
    partial void OnSubtitleHighlightColorChanged(string value)
    {
        foreach (var choice in HighlightChoices) choice.IsSelected = choice.Hex == value;
        OnStyleChanged();
    }
    partial void OnSubtitleHighlightWordChanged(bool value) => OnStyleChanged();
    partial void OnSubtitleUppercaseChanged(bool value) => OnStyleChanged();
    partial void OnSubtitleBoxChanged(bool value) => OnStyleChanged();

    private void OnStyleChanged()
    {
        if (_loadingStyle) return;
        var settings = _settings.Current.Clone();
        settings.SubtitleStyle = CurrentStyle;
        _settings.Save(settings);
        ScheduleLookUpdate();
    }

    [RelayCommand]
    private void ApplyPreset(string key)
    {
        var style = SubtitlePresets.Create(key);
        style.Position = SubtitlePosition; // yükseklik kullanıcının kendi tercihi, stil değişince kaybolmasın
        LoadStyle(style);
        var settings = _settings.Current.Clone();
        settings.SubtitleStyle = style;
        _settings.Save(settings);
        ScheduleLookUpdate();
    }

    [RelayCommand]
    private void SetHighlightColor(string hex) => SubtitleHighlightColor = hex;

    // ---- Adıma giriş / çıkış ----

    [RelayCommand(CanExecute = nameof(CanRender))]
    private void ContinueToLook() => EnterLookStep();

    private void EnterLookStep()
    {
        var clip = _clip!;
        LoadStyle(_settings.Current.SubtitleStyle);
        LoadLayers(_settings.Current.Layers);
        SetDocument(LoadSubtitleDocument(clip));
        LoadTexts(clip);
        LoadTransitions(_settings.Current.Transitions);
        OnPropertyChanged(nameof(CanUseYoutubeSubtitles));
        SubtitlesEnabled = clip.State.SubtitlesEnabled;
        LookDuration = Math.Max(1, _sourceInfo!.Duration.TotalSeconds);
        LookPreviewSeconds = _subtitles?.VisibleLines.FirstOrDefault() is { } first
            ? Math.Min(first.Start + 0.3, LookDuration)
            : LookDuration / 2;
        LookPreviewImage = null;
        Step = Step.Look;
        EnsurePreviewProxy(clip.HorizontalPath);
        ScheduleLookUpdate();
    }

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void BackToFrameFromLook()
    {
        StopPlayback();
        SaveSubtitlesIfDirty();
        SaveTextsIfDirty();
        Step = Step.Frame;
    }

    partial void OnSubtitlesEnabledChanged(bool value)
    {
        if (_clip is null || _clip.State.SubtitlesEnabled == value) return;
        _clip.State.SubtitlesEnabled = value;
        TrySaveClipState();
        ScheduleLookUpdate();
    }

    partial void OnSelectedSubtitleLineChanged(SubtitleLineViewModel? value)
    {
        if (value is null) return;
        LookPreviewSeconds = Math.Min(value.Line.Start + Math.Min(0.3, (value.Line.End - value.Line.Start) / 2), LookDuration);
    }

    partial void OnLookPreviewSecondsChanged(double value) => ScheduleLookUpdate();

    // ---- Altyazı belgesi ----

    private SubtitleDocument? LoadSubtitleDocument(Clip clip)
    {
        try
        {
            return File.Exists(clip.SubtitleDataPath) ? SubtitleDocument.FromJson(File.ReadAllText(clip.SubtitleDataPath)) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            _log.Error("altyazi.json okunamadı: " + clip.SubtitleDataPath, ex);
            return null;
        }
    }

    private void SetDocument(SubtitleDocument? document)
    {
        _subtitles = document;
        SubtitleLines.Clear();
        if (document is not null)
            foreach (var line in document.Lines)
                SubtitleLines.Add(new SubtitleLineViewModel(line, OnSubtitlesEdited, AddCorrectionFromSuggestion));
        HasSubtitleDocument = document is not null;
        _subtitlesDirty = false;
    }

    private void OnSubtitlesEdited()
    {
        _subtitlesDirty = true;
        ScheduleLookUpdate();
    }

    private void SaveSubtitlesIfDirty()
    {
        if (!_subtitlesDirty) return;
        SaveSubtitles();
    }

    private void SaveSubtitles()
    {
        if (_clip is null || _subtitles is null) return;
        try
        {
            File.WriteAllText(_clip.SubtitleDataPath, _subtitles.ToJson(), new UTF8Encoding(false));
            _subtitlesDirty = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("altyazi.json yazılamadı.", ex);
        }
    }

    /// <summary>Altyazı açık ve gösterilecek satır varsa ASS içeriği; yoksa null (altyazısız).</summary>
    private string? BuildAss() =>
        SubtitlesEnabled && _subtitles is not null && _subtitles.VisibleLines.Any() ? AssBuilder.Build(_subtitles, CurrentStyle) : null;

    // ---- Yazıya dökme ----

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task Transcribe() => TranscribeCore();

    [RelayCommand(CanExecute = nameof(IsIdle))]
    private Task Retranscribe() => _ui.Confirm(Strings.RetranscribeQuestion) ? TranscribeCore() : Task.CompletedTask;

    private Task TranscribeCore()
    {
        var clip = _clip!;
        var needsModel = !_transcriber.IsModelInstalled;
        if (needsModel && !_ui.Confirm(string.Format(Strings.ModelQuestion, _transcriber.ModelSizeMb))) return Task.CompletedTask;

        return RunOperationAsync(async ct =>
        {
            try
            {
                if (needsModel) await _transcriber.InstallModelAsync(CreateProgress(), ct);
                var document = await _transcriber.TranscribeAsync(clip.HorizontalPath, _settings.Current.SubtitleLanguage,
                    CreateProgress(), ct);
                SetDocument(document);
                SaveSubtitles();
                SubtitlesEnabled = true;
                if (document.VisibleLines.FirstOrDefault() is { } first) LookPreviewSeconds = Math.Min(first.Start + 0.3, LookDuration);
                ScheduleLookUpdate();
            }
            catch (OperationCanceledException)
            {
                ShowInfo(Strings.TranscribeCanceled);
                throw;
            }
        });
    }

    // ---- Terimler ve düzeltmeler ----

    [ObservableProperty] private string _newTerm = "";
    [ObservableProperty] private string _correctionWrong = "";
    [ObservableProperty] private string _correctionRight = "";

    [RelayCommand]
    private void AddTerm()
    {
        if (string.IsNullOrWhiteSpace(NewTerm)) return;
        try
        {
            _terms.AddTerm(NewTerm);
            NewTerm = "";
            ShowInfo(Strings.TermAdded);
        }
        catch (UserFacingException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void AddCorrection()
    {
        if (string.IsNullOrWhiteSpace(CorrectionWrong) || string.IsNullOrWhiteSpace(CorrectionRight)) return;
        AddCorrectionFromSuggestion(CorrectionWrong, CorrectionRight);
        CorrectionWrong = CorrectionRight = "";
    }

    /// <summary>Düzeltmeyi listeye yazar ve bu altyazıdaki aynı kelimelere de hemen uygular.</summary>
    private void AddCorrectionFromSuggestion(string wrong, string right)
    {
        try
        {
            _terms.AddCorrection(wrong, right);
        }
        catch (UserFacingException ex)
        {
            ErrorMessage = ex.Message;
            return;
        }

        var rules = TextCorrections.Parse(TextCorrections.FormatRule(wrong, right));
        foreach (var vm in SubtitleLines)
        {
            if (vm.Line.Words.Count == 0) continue;
            var corrected = TextCorrections.Apply(vm.Line.Words, rules);
            if (corrected.Select(w => w.Text).SequenceEqual(vm.Line.Words.Select(w => w.Text))) continue;
            vm.Line.Words = corrected;
            vm.Refresh();
            _subtitlesDirty = true;
        }
        ShowInfo(Strings.CorrectionAdded);
        ScheduleLookUpdate();
    }

    [RelayCommand]
    private void OpenTermsFile()
    {
        _terms.EnsureFiles();
        _ui.OpenFile(SubtitleTerms.TermsFile);
    }

    [RelayCommand]
    private void OpenCorrectionsFile()
    {
        _terms.EnsureFiles();
        _ui.OpenFile(SubtitleTerms.CorrectionsFile);
    }

    // ---- Önizleme ----

    private string? _proxySource;
    private string? _proxyPath;
    private bool _proxyReady;
    private CancellationTokenSource? _proxyCts;

    /// <summary>Önizlemelerin okuyacağı dosya: proxy hazırsa o (çok daha hızlı), değilse asıl kesit.</summary>
    private string PreviewInput(Clip clip) =>
        _proxyReady && _proxySource == clip.HorizontalPath && _proxyPath is not null ? _proxyPath : clip.HorizontalPath;

    /// <summary>Kesitin düşük çözünürlüklü önizleme kopyasını arka planda bir kez hazırlar.</summary>
    private async void EnsurePreviewProxy(string source)
    {
        if (_proxySource == source) return;
        DiscardPreviewProxy();
        _proxySource = source;
        var path = _proxyPath = TempFiles.NewPath(".mp4");
        var cts = _proxyCts = new CancellationTokenSource();
        try
        {
            await _render.CreateProxyAsync(source, path, cts.Token);
            if (cts.IsCancellationRequested || _proxyPath != path) return;
            _proxyReady = true;
            ScheduleLookUpdate();
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            // Proxy yoksa önizleme asıl dosyadan (daha yavaş) çizilmeye devam eder.
            _log.Error("Önizleme kopyası hazırlanamadı.", ex);
        }
        finally
        {
            if (_proxyCts == cts) _proxyCts = null;
            cts.Dispose();
        }
    }

    private void DiscardPreviewProxy()
    {
        _proxyCts?.Cancel();
        if (_proxyPath is { } old)
        {
            try { File.Delete(old); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        _proxySource = _proxyPath = null;
        _proxyReady = false;
    }

    /// <summary>Değişiklikleri kısa bir beklemeyle toplar: altyazıyı kaydeder ve önizleme karesini yeniler.</summary>
    private void ScheduleLookUpdate()
    {
        if (Step != Step.Look) return;
        if (_lookTimer is null)
        {
            _lookTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            _lookTimer.Tick += async (_, _) =>
            {
                _lookTimer.Stop();
                SaveSubtitlesIfDirty();
                SaveTextsIfDirty();
                await RefreshLookPreviewAsync();
            };
        }
        _lookTimer.Stop();
        _lookTimer.Start();
    }

    private async Task RefreshLookPreviewAsync()
    {
        if (Step != Step.Look || _clip is null || _sourceInfo is null) return;
        if (IsBusy)
        {
            // Video üretilirken ffmpeg'i ikinci kez çalıştırma; iş bitince yenilenir.
            ScheduleLookUpdate();
            return;
        }

        _lookPreviewCts?.Cancel();
        var cts = _lookPreviewCts = new CancellationTokenSource();
        var request = new RenderRequest(PreviewInput(_clip), "", _sourceInfo, ForegroundHeight, (int)Math.Round(CropX), BuildAss(),
            BuildLayers(), BuildTextAss());
        var png = TempFiles.NewPath(".png");
        try
        {
            await _render.RenderFrameAsync(request, Math.Clamp(LookPreviewSeconds, 0, Math.Max(0, LookDuration - 0.05)), png, cts.Token);
            if (cts.IsCancellationRequested) return;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(png);
            bitmap.EndInit();
            bitmap.Freeze();
            LookPreviewImage = bitmap;
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            _log.Error("Görünüm önizlemesi üretilemedi.", ex);
        }
        finally
        {
            if (_lookPreviewCts == cts) _lookPreviewCts = null;
            cts.Dispose();
            try { File.Delete(png); }
            catch (IOException) { }
        }
    }

    // ---- Oynatma önizlemesi (altyazı ve katmanlarla, sesli) ----

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlaybackButtonText), nameof(IsPlayingPreview))]
    private Uri? _lookPlaybackUri;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlaybackButtonText))]
    private bool _isPreparingPlayback;

    private CancellationTokenSource? _playbackCts;

    public bool IsPlayingPreview => LookPlaybackUri is not null;
    public string PlaybackButtonText => IsPlayingPreview || IsPreparingPlayback ? Strings.StopPreview : Strings.PlayPreview;

    /// <summary>Önizleme anından başlayan ~10 sn'lik küçük bir klip hazırlayıp oynatır; tekrar basılınca durdurur.</summary>
    [RelayCommand]
    private async Task TogglePlayback()
    {
        if (IsPlayingPreview || IsPreparingPlayback)
        {
            StopPlayback();
            return;
        }
        if (IsBusy || _clip is null || _sourceInfo is null) return;

        SaveSubtitlesIfDirty();
        var cts = _playbackCts = new CancellationTokenSource();
        var from = Math.Max(0, LookPreviewSeconds - 0.3);
        var seconds = Math.Min(10, LookDuration - from);
        if (seconds < 0.5) (from, seconds) = (Math.Max(0, LookDuration - 10), Math.Min(10, LookDuration));
        var output = TempFiles.NewPath(".mp4");
        var request = new RenderRequest(PreviewInput(_clip), "", _sourceInfo, ForegroundHeight, (int)Math.Round(CropX), BuildAss(),
            BuildLayers(), BuildTextAss());

        IsPreparingPlayback = true;
        try
        {
            await _render.RenderPreviewClipAsync(request, from, seconds, output, cts.Token);
            if (!cts.IsCancellationRequested && Step == Step.Look) LookPlaybackUri = new Uri(output);
        }
        catch (OperationCanceledException)
        {
        }
        catch (UserFacingException ex)
        {
            _log.Error("Oynatma önizlemesi hazırlanamadı.", ex);
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsPreparingPlayback = false;
            if (_playbackCts == cts) _playbackCts = null;
            cts.Dispose();
        }
    }

    public void StopPlayback()
    {
        _playbackCts?.Cancel();
        LookPlaybackUri = null;
    }

    /// <summary>Video üretimi bittikten sonra altyazıyı .srt olarak da kesit klasörüne yazar.</summary>
    private void WriteSrt(Clip clip)
    {
        if (_subtitles is null || !SubtitlesEnabled || !_subtitles.VisibleLines.Any()) return;
        var name = clip.State.SubtitleFile ?? clip.BaseName + ".srt";
        try
        {
            File.WriteAllText(Path.Combine(clip.Folder, name), SrtBuilder.Build(_subtitles), new UTF8Encoding(false));
            clip.State.SubtitleFile = name;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error(".srt yazılamadı.", ex);
        }
    }
}

public sealed partial class ColorChoice(string name, string hex) : ObservableObject
{
    public string Name { get; } = name;
    public string Hex { get; } = hex;
    [ObservableProperty] private bool _isSelected;
}
