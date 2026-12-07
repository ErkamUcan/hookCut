using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;

namespace Kesitci.App.ViewModels;

public sealed record PositionChoice(OverlayPosition Value, string Name);

/// <summary>Seçilebilir çerçeve ya da animasyon: küçük resmiyle listede görünür.</summary>
public sealed partial class AssetItem(string key, string name, string? thumbnail) : ObservableObject
{
    public string Key { get; } = key;
    public string Name { get; } = name;
    public string? Thumbnail { get; } = thumbnail;
    [ObservableProperty] private bool _isSelected;
}

/// <summary>Görünüm adımının Logo, Çerçeve ve Abone ol sekmeleri. Ayarlar kanal şablonu olarak saklanır.</summary>
public sealed partial class MainViewModel
{
    private bool _loadingLayers;

    public IReadOnlyList<PositionChoice> PositionChoices { get; } =
    [
        new(OverlayPosition.TopLeft, Strings.PositionTopLeft),
        new(OverlayPosition.TopCenter, Strings.PositionTopCenter),
        new(OverlayPosition.TopRight, Strings.PositionTopRight),
        new(OverlayPosition.Center, Strings.PositionCenter),
        new(OverlayPosition.BottomLeft, Strings.PositionBottomLeft),
        new(OverlayPosition.BottomCenter, Strings.PositionBottomCenter),
        new(OverlayPosition.BottomRight, Strings.PositionBottomRight),
    ];

    public List<TimingChoice> TimingChoices { get; } =
    [
        new(SubscribeTiming.Start, Strings.SubscribeAtStart),
        new(SubscribeTiming.End, Strings.SubscribeAtEnd),
        new(SubscribeTiming.Both, Strings.SubscribeBoth),
    ];

    public int LogoMinSize => LayerSettings.MinLogoSize;
    public int LogoMaxSize => LayerSettings.MaxLogoSize;
    public int SubscribeMinSize => LayerSettings.MinSubscribeSize;
    public int SubscribeMaxSize => LayerSettings.MaxSubscribeSize;

    // ---- Logo ----

    [ObservableProperty] private bool _logoEnabled;
    [ObservableProperty] private string? _logoFile;
    [ObservableProperty] private OverlayPosition _logoPosition = OverlayPosition.TopRight;
    [ObservableProperty] private int _logoSize = 22;
    [ObservableProperty] private int _logoOpacity = 90;
    [ObservableProperty] private string? _logoWarning;

    public bool HasLogo => LogoFile is not null && File.Exists(LogoFile);

    partial void OnLogoEnabledChanged(bool value) => OnLayersChanged();
    partial void OnLogoFileChanged(string? value)
    {
        OnPropertyChanged(nameof(HasLogo));
        OnLayersChanged();
    }
    partial void OnLogoPositionChanged(OverlayPosition value) => OnLayersChanged();
    partial void OnLogoSizeChanged(int value) => OnLayersChanged();
    partial void OnLogoOpacityChanged(int value) => OnLayersChanged();

    [RelayCommand]
    private void PickLogo()
    {
        var file = _ui.PickImageFile(Strings.LogoPickTitle);
        if (file is null) return;
        try
        {
            // Kopyası saklanır: asıl dosya taşınsa ya da silinse de logo çalışmaya devam eder.
            var dir = Path.Combine(AppPaths.UserDataDir, "logo");
            Directory.CreateDirectory(dir);
            var copy = Path.Combine(dir, "logo-" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(file).ToLowerInvariant());
            File.Copy(file, copy, overwrite: true);
            LogoWarning = OverlayAssets.HasTransparentBackground(copy) ? null : Strings.LogoNotTransparent;
            LogoFile = copy;
            LogoEnabled = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException
                                       or System.Runtime.InteropServices.COMException or ArgumentException)
        {
            _log.Error("Logo eklenemedi: " + file, ex);
            ErrorMessage = Strings.LogoFailed;
        }
    }

    // ---- Çerçeve ----

    [ObservableProperty] private bool _frameEnabled;
    [ObservableProperty] private string _frameKey = "ince-beyaz";
    [ObservableProperty] private string? _customFrameFile;

    private List<AssetItem>? _frameItems;

    public IReadOnlyList<AssetItem> FrameItems => _frameItems ??= OverlayAssets.Frames
        .Select(f => new AssetItem(f.Key, f.Name, SafeAsset(() => OverlayAssets.FramePath(f.Key))))
        .Append(new AssetItem(OverlayAssets.CustomFrameKey, Strings.FrameCustom, null))
        .ToList();

    partial void OnFrameEnabledChanged(bool value) => OnLayersChanged();
    partial void OnFrameKeyChanged(string value)
    {
        foreach (var item in FrameItems) item.IsSelected = item.Key == value;
        OnLayersChanged();
    }
    partial void OnCustomFrameFileChanged(string? value) => OnLayersChanged();

    [RelayCommand]
    private void SelectFrame(string key)
    {
        if (key == OverlayAssets.CustomFrameKey && (CustomFrameFile is null || !File.Exists(CustomFrameFile)))
        {
            PickCustomFrame();
            if (CustomFrameFile is null) return;
        }
        FrameKey = key;
        FrameEnabled = true;
    }

    [RelayCommand]
    private void PickCustomFrame()
    {
        var file = _ui.PickImageFile(Strings.FramePickTitle);
        if (file is null) return;
        try
        {
            var dir = Path.Combine(AppPaths.UserDataDir, "cerceve");
            Directory.CreateDirectory(dir);
            var copy = Path.Combine(dir, "cerceve-" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(file).ToLowerInvariant());
            File.Copy(file, copy, overwrite: true);
            CustomFrameFile = copy;
            FrameKey = OverlayAssets.CustomFrameKey;
            FrameEnabled = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("Çerçeve eklenemedi: " + file, ex);
            ErrorMessage = Strings.LogoFailed;
        }
    }

    // ---- Abone ol ----

    [ObservableProperty] private bool _subscribeEnabled;
    [ObservableProperty] private string _subscribeStyle = "buton";
    [ObservableProperty] private OverlayPosition _subscribePosition = OverlayPosition.TopCenter;
    [ObservableProperty] private int _subscribeSize = 50;
    [ObservableProperty] private SubscribeTiming _subscribeTiming = SubscribeTiming.Start;

    private List<AssetItem>? _subscribeItems;

    public IReadOnlyList<AssetItem> SubscribeItems => _subscribeItems ??= OverlayAssets.SubscribeStyles
        .Select(s => new AssetItem(s.Key, s.Name, SafeAsset(() => OverlayAssets.SubscribeThumbnail(s.Key))))
        .ToList();

    partial void OnSubscribeEnabledChanged(bool value) => OnLayersChanged();
    partial void OnSubscribeStyleChanged(string value)
    {
        foreach (var item in SubscribeItems) item.IsSelected = item.Key == value;
        OnLayersChanged();
    }
    partial void OnSubscribePositionChanged(OverlayPosition value) => OnLayersChanged();
    partial void OnSubscribeSizeChanged(int value) => OnLayersChanged();
    partial void OnSubscribeTimingChanged(SubscribeTiming value) => OnLayersChanged();

    [RelayCommand]
    private void SelectSubscribeStyle(string key)
    {
        SubscribeStyle = key;
        SubscribeEnabled = true;
        ShowSubscribeInPreview();
    }

    /// <summary>Animasyon yalnızca belli saniyelerde görünür; önizlemeyi o ana götürür.</summary>
    [RelayCommand]
    private void ShowSubscribeInPreview()
    {
        var times = SubscribeSchedule.StartTimes(SubscribeTiming, LookDuration, OverlayAssets.SubscribeSeconds);
        if (times.Count > 0) LookPreviewSeconds = Math.Min(times[0] + 1.4, LookDuration);
    }

    // ---- Ortak ----

    private void LoadLayers(LayerSettings layers)
    {
        _loadingLayers = true;
        LogoEnabled = layers.LogoEnabled;
        LogoFile = layers.LogoFile is { } f && File.Exists(f) ? f : null;
        LogoPosition = layers.LogoPosition;
        LogoSize = Math.Clamp(layers.LogoSize, LayerSettings.MinLogoSize, LayerSettings.MaxLogoSize);
        LogoOpacity = Math.Clamp(layers.LogoOpacity, 20, 100);
        FrameEnabled = layers.FrameEnabled;
        CustomFrameFile = layers.CustomFrameFile is { } c && File.Exists(c) ? c : null;
        FrameKey = layers.FrameKey;
        SubscribeEnabled = layers.SubscribeEnabled;
        SubscribeStyle = layers.SubscribeStyle;
        SubscribePosition = layers.SubscribePosition;
        SubscribeSize = Math.Clamp(layers.SubscribeSize, LayerSettings.MinSubscribeSize, LayerSettings.MaxSubscribeSize);
        SubscribeTiming = layers.SubscribeTiming;
        foreach (var item in FrameItems) item.IsSelected = item.Key == FrameKey;
        foreach (var item in SubscribeItems) item.IsSelected = item.Key == SubscribeStyle;
        _loadingLayers = false;
    }

    private void OnLayersChanged()
    {
        if (_loadingLayers) return;
        var settings = _settings.Current.Clone();
        settings.Layers = new LayerSettings
        {
            LogoEnabled = LogoEnabled,
            LogoFile = LogoFile,
            LogoPosition = LogoPosition,
            LogoSize = LogoSize,
            LogoOpacity = LogoOpacity,
            FrameEnabled = FrameEnabled,
            FrameKey = FrameKey,
            CustomFrameFile = CustomFrameFile,
            SubscribeEnabled = SubscribeEnabled,
            SubscribeStyle = SubscribeStyle,
            SubscribePosition = SubscribePosition,
            SubscribeSize = SubscribeSize,
            SubscribeTiming = SubscribeTiming,
        };
        _settings.Save(settings);
        ScheduleLookUpdate();
    }

    /// <summary>Açık olan katmanları ffmpeg'e verilecek hale getirir. Dosyası kaybolmuş katman sessizce atlanır.</summary>
    private RenderLayers BuildLayers()
    {
        ImageOverlay? frame = null;
        if (FrameEnabled)
        {
            var path = FrameKey == OverlayAssets.CustomFrameKey ? CustomFrameFile : SafeAsset(() => OverlayAssets.FramePath(FrameKey));
            if (path is not null && File.Exists(path)) frame = new ImageOverlay(path, OverlayPosition.TopLeft, 100);
        }

        ImageOverlay? logo = LogoEnabled && HasLogo ? new ImageOverlay(LogoFile!, LogoPosition, LogoSize, LogoOpacity) : null;

        var animations = new List<AnimationOverlay>();
        if (SubscribeEnabled && SafeAsset(() => OverlayAssets.SubscribePattern(SubscribeStyle)) is { } pattern)
        {
            foreach (var start in SubscribeSchedule.StartTimes(SubscribeTiming, LookDuration, OverlayAssets.SubscribeSeconds))
                animations.Add(new AnimationOverlay(pattern, OverlayAssets.FrameRate, start, SubscribePosition, SubscribeSize));
        }

        return new RenderLayers(frame, logo, animations, BuildTransitions());
    }

    private string? SafeAsset(Func<string> create)
    {
        try { return create(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _log.Error("Görsel üretilemedi.", ex);
            return null;
        }
    }
}

public sealed record TimingChoice(SubscribeTiming Value, string Name);
