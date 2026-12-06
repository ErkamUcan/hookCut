using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kesitci.Core.Subtitles;

/// <summary>Tek kelime ve kesit başına göre saniye cinsinden zamanı.</summary>
public sealed class SubtitleWord
{
    public string Text { get; set; } = "";
    public double Start { get; set; }
    public double End { get; set; }

    /// <summary>Kullanıcının vurguladığı kelime: satır boyunca renkli ve biraz büyük durur.</summary>
    public bool Emphasized { get; set; }

    public SubtitleWord() { }

    public SubtitleWord(string text, double start, double end)
    {
        Text = text;
        Start = start;
        End = end;
    }
}

/// <summary>Ekranda aynı anda görünen 2–4 kelimelik altyazı satırı.</summary>
public sealed class SubtitleLine
{
    public List<SubtitleWord> Words { get; set; } = [];
    public double Start { get; set; }
    public double End { get; set; }

    /// <summary>Gizlenen satır videoya yazılmaz (ör. konuşmacının okuduğu ama gösterilmeyecek kısım).</summary>
    public bool Hidden { get; set; }

    /// <summary>Arapça satırda Whisper'ın yazdığı yerine kullanıcının yapıştırdığı Arapça metin ve isteğe bağlı meal gösterilir.</summary>
    public bool IsArabic { get; set; }
    public string ArabicText { get; set; } = "";
    public string Meaning { get; set; } = "";

    [JsonIgnore]
    public string Text => string.Join(' ', Words.Select(w => w.Text));

    public static SubtitleLine FromWords(IReadOnlyList<SubtitleWord> words) =>
        new() { Words = [.. words], Start = words[0].Start, End = words[^1].End };

    /// <summary>
    /// Kullanıcı satırın metnini düzeltince kelimeleri yeniden kurar. Kelime sayısı aynıysa zamanlar ve vurgular
    /// korunur; değilse satırın süresi kelimelere harf sayısına göre paylaştırılır.
    /// </summary>
    public void SetText(string text)
    {
        var parts = SplitWords(text);
        if (parts.Count == 0)
        {
            Words = [];
            return;
        }

        if (parts.Count == Words.Count)
        {
            for (var i = 0; i < parts.Count; i++) Words[i].Text = parts[i];
            return;
        }

        var total = parts.Sum(p => p.Length);
        var duration = Math.Max(0.01, End - Start);
        var words = new List<SubtitleWord>(parts.Count);
        var t = Start;
        foreach (var part in parts)
        {
            var span = duration * part.Length / total;
            words.Add(new SubtitleWord(part, Math.Round(t, 3), Math.Round(t + span, 3)));
            t += span;
        }
        words[^1].End = End;
        Words = words;
    }

    public static List<string> SplitWords(string text) =>
        [.. text.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
}

public sealed class SubtitleDocument
{
    public const string FileName = "altyazi.json";

    public int Version { get; set; } = 1;
    public List<SubtitleLine> Lines { get; set; } = [];

    [JsonIgnore]
    public IEnumerable<SubtitleLine> VisibleLines =>
        Lines.Where(l => !l.Hidden && (l.IsArabic ? l.ArabicText.Trim().Length > 0 || l.Meaning.Trim().Length > 0 : l.Words.Count > 0));

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public static SubtitleDocument? FromJson(string json) => JsonSerializer.Deserialize<SubtitleDocument>(json, JsonOptions);

    public static string FormatTime(double seconds) =>
        TimeSpan.FromSeconds(Math.Max(0, seconds)).ToString(@"m\:ss", CultureInfo.InvariantCulture);
}
