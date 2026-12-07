using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kesitci.Core.Texts;

public enum TextAnimation
{
    BlurIn, WordRise, MaskReveal, TrackingIn, Settle, Marker,
    CinemaTitle, LowerThird, LightSweep, Quote, Stamp,
}

public enum TextSpeed { VerySlow, Slow, Normal, Fast, VeryFast }

/// <summary>Videoya eklenen bir yazı (altyazıdan bağımsız). Konumlar 1080x1920'ye göredir.</summary>
public sealed class TextOverlay
{
    public const int MinSize = 40, MaxSize = 300;
    public const int MinY = 160, MaxY = 1480; // alttaki ~420 piksel Shorts düğmelerinin altında kalır

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = "";
    /// <summary>İkinci satır: künyede unvan, alıntıda kaynak, damgada tarih, başlıklarda alt yazı. Boş olabilir.</summary>
    public string SubText { get; set; } = "";
    public TextAnimation Animation { get; set; }
    public TextSpeed Speed { get; set; } = TextSpeed.Normal;
    public string Font { get; set; } = "montserrat";
    public string Color { get; set; } = "#FFFFFF";
    /// <summary>Vurgu kalemi rengi ya da ışık geçişinde yazının altın rengi.</summary>
    public string AccentColor { get; set; } = "#FFD400";
    public int Size { get; set; } = 90;
    /// <summary>Yazının dikey merkezi (piksel, 1920 yüksekliğe göre).</summary>
    public int Y { get; set; } = 860;
    public double Start { get; set; }
    public double Duration { get; set; } = 3.5;
    /// <summary>Vurgu kalemi: işaretlenecek kelime(ler). Boşsa son kelime.</summary>
    public string HighlightWord { get; set; } = "";

    public TextOverlay Clone() => (TextOverlay)MemberwiseClone();

    public static TextOverlay Create(TextAnimation animation, double start)
    {
        var info = TextAnimations.Get(animation);
        var overlay = new TextOverlay { Animation = animation, Start = Math.Max(0, start) };
        info.ApplyDefaults(overlay);
        overlay.Text = info.SampleText;
        overlay.SubText = info.SampleSubText;
        return overlay;
    }
}

/// <summary>Bir kesitin yazıları; kesit klasöründe "yazilar.json" olarak durur.</summary>
public sealed class TextOverlayDocument
{
    public const string FileName = "yazilar.json";

    public List<TextOverlay> Items { get; set; } = [];

    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public string ToJson() => JsonSerializer.Serialize(this, Json);
    public static TextOverlayDocument FromJson(string json) => JsonSerializer.Deserialize<TextOverlayDocument>(json, Json) ?? new();
}

/// <summary>Bir animasyonun adı, açıklaması, kullanım ipucu ve varsayılan görünümü.</summary>
public sealed record TextAnimationInfo(
    TextAnimation Id, string Name, string Description, string Tip,
    string Font, int Size, int Y, string Color, string AccentColor, double Duration,
    bool UsesSubText, bool UsesHighlight, bool UsesAccent, string SampleText, string SampleSubText)
{
    public void ApplyDefaults(TextOverlay overlay)
    {
        overlay.Font = Font;
        overlay.Size = Size;
        overlay.Y = Y;
        overlay.Color = Color;
        overlay.AccentColor = AccentColor;
        overlay.Duration = Duration;
    }
}

public static class TextAnimations
{
    public static IReadOnlyList<TextAnimationInfo> All { get; } =
    [
        new(TextAnimation.BlurIn, Strings.AnimBlurIn, Strings.AnimBlurInDesc, Strings.AnimBlurInTip,
            "montserrat", 145, 860, "#FFFFFF", "#FFD400", 3.5, false, false, false, Strings.AnimBlurInSample, ""),
        new(TextAnimation.WordRise, Strings.AnimWordRise, Strings.AnimWordRiseDesc, Strings.AnimWordRiseTip,
            "poppins", 136, 860, "#FFFFFF", "#FFD400", 4, false, false, false, Strings.AnimWordRiseSample, ""),
        new(TextAnimation.MaskReveal, Strings.AnimMask, Strings.AnimMaskDesc, Strings.AnimMaskTip,
            "anton", 240, 860, "#FFFFFF", "#FFD400", 3.5, false, false, false, Strings.AnimMaskSample, ""),
        new(TextAnimation.TrackingIn, Strings.AnimTracking, Strings.AnimTrackingDesc, Strings.AnimTrackingTip,
            "montserrat", 186, 860, "#FFFFFF", "#FFD400", 3.5, true, false, false, Strings.AnimTrackingSample, Strings.AnimTrackingSampleSub),
        new(TextAnimation.Settle, Strings.AnimSettle, Strings.AnimSettleDesc, Strings.AnimSettleTip,
            "anton", 200, 440, "#FFFFFF", "#FFD400", 3, false, false, false, Strings.AnimSettleSample, ""),
        new(TextAnimation.Marker, Strings.AnimMarker, Strings.AnimMarkerDesc, Strings.AnimMarkerTip,
            "poppins", 132, 860, "#FFFFFF", "#FFD400", 3.5, false, true, true, Strings.AnimMarkerSample, ""),
        new(TextAnimation.CinemaTitle, Strings.AnimCinema, Strings.AnimCinemaDesc, Strings.AnimCinemaTip,
            "cormorant", 92, 860, "#FFFFFF", "#FFD400", 5.5, true, false, false, Strings.AnimCinemaSample, Strings.AnimCinemaSampleSub),
        new(TextAnimation.LowerThird, Strings.AnimLowerThird, Strings.AnimLowerThirdDesc, Strings.AnimLowerThirdTip,
            "montserrat", 120, 1200, "#FFFFFF", "#FFFFFF", 4.5, true, false, true, Strings.AnimLowerThirdSample, Strings.AnimLowerThirdSampleSub),
        new(TextAnimation.LightSweep, Strings.AnimSweep, Strings.AnimSweepDesc, Strings.AnimSweepTip,
            "abril", 220, 860, "#D9C28E", "#FFF9EA", 3.5, false, false, true, Strings.AnimSweepSample, ""),
        new(TextAnimation.Quote, Strings.AnimQuote, Strings.AnimQuoteDesc, Strings.AnimQuoteTip,
            "cormorant-italik", 130, 860, "#FFFFFF", "#FFD400", 6, true, false, false, Strings.AnimQuoteSample, Strings.AnimQuoteSampleSub),
        new(TextAnimation.Stamp, Strings.AnimStamp, Strings.AnimStampDesc, Strings.AnimStampTip,
            "mono", 70, 360, "#FFFFFF", "#FFD400", 4, true, false, false, Strings.AnimStampSample, Strings.AnimStampSampleSub),
    ];

    public static TextAnimationInfo Get(TextAnimation id) => All.FirstOrDefault(a => a.Id == id) ?? All[0];

    /// <summary>Hız kademesinin süre çarpanı: giriş, çıkış ve kelime/harf araları bununla ölçeklenir.</summary>
    public static double DurationFactor(TextSpeed speed) => speed switch
    {
        TextSpeed.VerySlow => 1.6,
        TextSpeed.Slow => 1.25,
        TextSpeed.Fast => 0.8,
        TextSpeed.VeryFast => 0.6,
        _ => 1,
    };

    public static string SpeedName(TextSpeed speed) => speed switch
    {
        TextSpeed.VerySlow => Strings.SpeedVerySlow,
        TextSpeed.Slow => Strings.SpeedSlow,
        TextSpeed.Fast => Strings.SpeedFast,
        TextSpeed.VeryFast => Strings.SpeedVeryFast,
        _ => Strings.SpeedNormal,
    };
}
