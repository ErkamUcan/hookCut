using System.Text.Encodings.Web;
using System.Text.Json;

namespace Kesitci.Core.Infrastructure;

public sealed class AppSettings
{
    public const int DefaultForegroundHeight = 1400;

    /// <summary>Boşsa Videolar\Shorts kullanılır.</summary>
    public string? OutputRoot { get; set; }
    public int ForegroundHeight { get; set; } = DefaultForegroundHeight;
    public string FixedTags { get; set; } = "";
    public string? LastClipFolder { get; set; }

    /// <summary>Son dikey videonun kaynağı (link ya da yerel dosya yolu) ve kadraj merkezinin ön plan genişliğine oranı (0–1).</summary>
    public string? LastCropLink { get; set; }
    public double? LastCropCenter { get; set; }

    /// <summary>Yazı katmanında son seçilen animasyon ve hız; yeni yazı bunlarla başlar.</summary>
    public Texts.TextAnimation LastTextAnimation { get; set; } = Texts.TextAnimation.BlurIn;
    public Texts.TextSpeed LastTextSpeed { get; set; } = Texts.TextSpeed.Normal;

    /// <summary>Altyazı görünümü (kanal şablonu): son seçilen stil sonraki videolarda da kullanılır.</summary>
    public Subtitles.SubtitleStyle SubtitleStyle { get; set; } = new();

    /// <summary>Arayüz dili: "tr" (varsayılan) ya da "en".</summary>
    public string UiLanguage { get; set; } = "tr";

    /// <summary>Konuşma tanıma dili: "tr", "ar", "en" ya da "auto" (otomatik algıla).</summary>
    public string SubtitleLanguage { get; set; } = "tr";

    public Media.LayerSettings Layers { get; set; } = new();

    /// <summary>Videonun giriş/çıkış efekti (kanal şablonu).</summary>
    public Media.TransitionSettings Transitions { get; set; } = new();

    public string EffectiveOutputRoot => string.IsNullOrWhiteSpace(OutputRoot) ? AppPaths.DefaultOutputRoot : OutputRoot;

    public AppSettings Clone()
    {
        var copy = (AppSettings)MemberwiseClone();
        copy.SubtitleStyle = SubtitleStyle.Clone();
        copy.Layers = Layers.Clone();
        copy.Transitions = Transitions.Clone();
        return copy;
    }
}

public sealed class SettingsService(IAppLog log)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public AppSettings Current { get; private set; } = new();

    public void Load()
    {
        try
        {
            if (File.Exists(AppPaths.SettingsFile))
                Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(AppPaths.SettingsFile)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            log.Error("Ayar dosyası okunamadı, varsayılanlar kullanılıyor.", ex);
            Current = new();
        }

        if (Current.ForegroundHeight is < 1000 or > 1920) Current.ForegroundHeight = AppSettings.DefaultForegroundHeight;
    }

    public void Save(AppSettings settings)
    {
        Current = settings;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(AppPaths.SettingsFile)!);
            File.WriteAllText(AppPaths.SettingsFile, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Ayar dosyası yazılamadı.", ex);
        }
    }
}
