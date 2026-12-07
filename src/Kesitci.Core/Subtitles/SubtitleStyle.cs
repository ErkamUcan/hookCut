namespace Kesitci.Core.Subtitles;

/// <summary>Uygulamayla gelen açık lisanslı (OFL) bir yazı tipi. AssName, libass'ın tanıdığı aile adıdır.</summary>
public sealed record SubtitleFont(string Key, string DisplayName, string FileName, string AssName, bool Bold, bool Italic = false);

public static class SubtitleFonts
{
    public static readonly IReadOnlyList<SubtitleFont> All =
    [
        new("montserrat", "Montserrat", "Montserrat-ExtraBold.ttf", "Montserrat ExtraBold", false),
        new("poppins", "Poppins", "Poppins-Bold.ttf", "Poppins", true),
        new("bebas", "Bebas Neue", "BebasNeue-Regular.ttf", "Bebas Neue", false),
        new("anton", "Anton", "Anton-Regular.ttf", "Anton", false),
        new("abril", "Abril Fatface", "AbrilFatface-Regular.ttf", "Abril Fatface", false),
    ];

    /// <summary>Arapça satırlar için (harekeler ve ﷺ dahil).</summary>
    public static readonly SubtitleFont Arabic = new("amiri", "Amiri", "Amiri-Bold.ttf", "Amiri", true);

    public static IEnumerable<SubtitleFont> AllWithArabic => All.Append(Arabic);

    /// <summary>Yalnızca yazı katmanında: film/belgesel tarzı için serif ve daktilo yazı tipleri.</summary>
    public static readonly IReadOnlyList<SubtitleFont> TextExtras =
    [
        new("cormorant", "Cormorant Garamond", "CormorantGaramond-SemiBold.otf", "Cormorant Garamond SemiBold", false),
        new("cormorant-italik", "Cormorant Garamond Italic", "CormorantGaramond-SemiBoldItalic.otf", "Cormorant Garamond SemiBold", false, Italic: true),
        new("mono", "IBM Plex Mono", "IBMPlexMono-Medium.ttf", "IBM Plex Mono Medium", false),
    ];

    /// <summary>Yazı katmanında seçilebilen bütün yazı tipleri.</summary>
    public static readonly IReadOnlyList<SubtitleFont> ForText = [.. All, .. TextExtras];

    /// <summary>Uygulamayla gelen bütün yazı tipi dosyaları (ffmpeg klasörüne açılanlar).</summary>
    public static IEnumerable<SubtitleFont> Everything => AllWithArabic.Concat(TextExtras);

    public static SubtitleFont FindForText(string key) => ForText.FirstOrDefault(f => f.Key == key) ?? All[0];

    public static SubtitleFont Find(string key) => All.FirstOrDefault(f => f.Key == key) ?? All[0];
}

/// <summary>Altyazının görünümü. Ayarlarda "kanal şablonu" olarak saklanır; bir sonraki videoda aynısı gelir.</summary>
public sealed class SubtitleStyle
{
    public const int MinSize = 50, MaxSize = 130;

    /// <summary>
    /// Alt kenardan uzaklık (1920 piksel yüksekliğe göre). Alttaki ~380 piksel Shorts'ta başlık/açıklama yazısının altında
    /// kalabilir; kullanıcı isterse yine de en alta kadar indirebilsin diye sınır 80.
    /// </summary>
    public const int MinPosition = 80, MaxPosition = 1100;

    public string Preset { get; set; } = SubtitlePresets.Classic;
    public string Font { get; set; } = "montserrat";
    public int Size { get; set; } = 80;
    public int Position { get; set; } = 560;
    public string TextColor { get; set; } = "#FFFFFF";
    public string HighlightColor { get; set; } = "#FFD400";
    public bool HighlightCurrentWord { get; set; } = true;
    public bool Uppercase { get; set; }
    public bool Box { get; set; }

    public SubtitleStyle Clone() => (SubtitleStyle)MemberwiseClone();

    /// <summary>Elle bozulmuş ayar dosyasına karşı değerleri sınırlar içine alır.</summary>
    public SubtitleStyle Normalized()
    {
        var copy = Clone();
        copy.Size = Math.Clamp(Size, MinSize, MaxSize);
        copy.Position = Math.Clamp(Position, MinPosition, MaxPosition);
        copy.Font = SubtitleFonts.Find(Font).Key;
        if (!AssColor.IsValidHex(TextColor)) copy.TextColor = "#FFFFFF";
        if (!AssColor.IsValidHex(HighlightColor)) copy.HighlightColor = "#FFD400";
        return copy;
    }
}

public sealed record SubtitlePreset(string Key, string DisplayName, Action<SubtitleStyle> Apply);

/// <summary>Tek tıkla seçilen hazır stiller; sonra yazı tipi, boyut, renk ayrıca değiştirilebilir.</summary>
public static class SubtitlePresets
{
    public const string Classic = "klasik";

    public static readonly IReadOnlyList<SubtitlePreset> All =
    [
        new(Classic, Strings.PresetClassic, s => Set(s, "montserrat", 80, "#FFFFFF", "#FFD400", highlight: true, upper: false, box: false)),
        new("kutulu", Strings.PresetBoxed, s => Set(s, "poppins", 72, "#FFFFFF", "#FFD400", highlight: true, upper: false, box: true)),
        new("buyuk", Strings.PresetUppercase, s => Set(s, "anton", 96, "#FFFFFF", "#3DDC84", highlight: true, upper: true, box: false)),
        new("zarif", Strings.PresetElegant, s => Set(s, "abril", 84, "#FFFFFF", "#FFB347", highlight: true, upper: false, box: false)),
        new("sade", Strings.PresetPlain, s => Set(s, "poppins", 70, "#FFFFFF", "#FFD400", highlight: false, upper: false, box: false)),
    ];

    private static void Set(SubtitleStyle s, string font, int size, string text, string highlightColor, bool highlight, bool upper, bool box)
    {
        s.Font = font;
        s.Size = size;
        s.TextColor = text;
        s.HighlightColor = highlightColor;
        s.HighlightCurrentWord = highlight;
        s.Uppercase = upper;
        s.Box = box;
    }

    public static SubtitleStyle Create(string key)
    {
        var style = new SubtitleStyle { Preset = key };
        (All.FirstOrDefault(p => p.Key == key) ?? All[0]).Apply(style);
        return style;
    }
}

/// <summary>Kullanıcının seçebileceği vurgu renkleri (ad, #RRGGBB).</summary>
public static class SubtitleColors
{
    public static readonly IReadOnlyList<(string Name, string Hex)> Highlights =
    [
        (Strings.ColorYellow, "#FFD400"),
        (Strings.ColorGreen, "#3DDC84"),
        (Strings.ColorOrange, "#FFB347"),
        (Strings.ColorRed, "#FF5A5A"),
        (Strings.ColorBlue, "#4DA3FF"),
        (Strings.ColorPink, "#FF7AC6"),
    ];
}

public static class AssColor
{
    public static bool IsValidHex(string? hex) =>
        hex is { Length: 7 } && hex[0] == '#' && hex.Skip(1).All(Uri.IsHexDigit);

    /// <summary>"#RRGGBB" → ASS'in "&amp;HAABBGGRR" biçimi. alpha: 0 = opak, 255 = tamamen saydam.</summary>
    public static string FromHex(string hex, byte alpha = 0)
    {
        if (!IsValidHex(hex)) hex = "#FFFFFF";
        return $"&H{alpha:X2}{hex[5..7]}{hex[3..5]}{hex[1..3]}".ToUpperInvariant();
    }
}
