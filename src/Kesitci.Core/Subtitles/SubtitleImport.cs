using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Kesitci.Core.Subtitles;

/// <summary>Dışarıdan gelen altyazının bir satırı (saniye).</summary>
public sealed record SubtitleCue(double Start, double End, string Text);

/// <summary>Altyazı içe aktarmanın sonucu: belge ve videonun tamamına ait bir dosyadan kesit aralığı alındı mı.</summary>
/// <param name="EstimatedTimes">Kelime zamanları satır süresinden tahmin edildi (dosyada kelime zamanı yoktu).</param>
public sealed record SubtitleImportResult(SubtitleDocument Document, bool TrimmedToClip, bool EstimatedTimes);

/// <summary>
/// Harici altyazıyı (SRT, WebVTT, ASS/SSA) okur ve uygulamanın altyazı belgesine çevirir. Uzun satırlar Shorts tarzı
/// 2–4 kelimelik satırlara bölünür; kelime zamanları satırın süresine harf sayısına göre paylaştırılır (tahmin).
/// </summary>
public static partial class SubtitleImport
{
    public static readonly string[] Extensions = [".srt", ".vtt", ".ass", ".ssa"];

    public static List<SubtitleCue> Parse(string content)
    {
        content = content.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
        var cues = content.Contains("[Events]", StringComparison.OrdinalIgnoreCase) && content.Contains("Dialogue:", StringComparison.Ordinal)
            ? ParseAss(content)
            : ParseTimed(content);
        return RemoveRollingDuplicates(cues.Where(c => c.End > c.Start && c.Text.Length > 0).OrderBy(c => c.Start).ToList());
    }

    /// <summary>SRT ve WebVTT: "00:01:02,500 --> 00:01:04,000" (VTT'de saat isteğe bağlı, nokta ile).</summary>
    private static List<SubtitleCue> ParseTimed(string content)
    {
        var cues = new List<SubtitleCue>();
        foreach (var block in content.Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = block.Split('\n');
            var timeIndex = Array.FindIndex(lines, l => l.Contains("-->", StringComparison.Ordinal));
            if (timeIndex < 0) continue;
            var match = CueTime().Match(lines[timeIndex]);
            if (!match.Success) continue;
            var text = string.Join(' ', lines.Skip(timeIndex + 1));
            cues.Add(new SubtitleCue(ParseTime(match.Groups[1].Value), ParseTime(match.Groups[2].Value), Clean(text)));
        }
        return cues;
    }

    private static List<SubtitleCue> ParseAss(string content)
    {
        var cues = new List<SubtitleCue>();
        int startIdx = 1, endIdx = 2, textIdx = 9;
        var inEvents = false;
        foreach (var line in content.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('[')) { inEvents = trimmed.Equals("[Events]", StringComparison.OrdinalIgnoreCase); continue; }
            if (!inEvents) continue;
            if (trimmed.StartsWith("Format:", StringComparison.OrdinalIgnoreCase))
            {
                var fields = trimmed[7..].Split(',').Select(f => f.Trim().ToLowerInvariant()).ToList();
                startIdx = fields.IndexOf("start");
                endIdx = fields.IndexOf("end");
                textIdx = fields.IndexOf("text");
                continue;
            }
            if (!trimmed.StartsWith("Dialogue:", StringComparison.OrdinalIgnoreCase) || startIdx < 0 || endIdx < 0 || textIdx < 0) continue;
            // Metin son alandır ve içinde virgül olabilir.
            var parts = trimmed[9..].Split(',', textIdx + 1);
            if (parts.Length <= textIdx) continue;
            var text = AssTag().Replace(parts[textIdx], "").Replace("\\N", " ").Replace("\\n", " ").Replace("\\h", " ");
            cues.Add(new SubtitleCue(ParseTime(parts[startIdx].Trim()), ParseTime(parts[endIdx].Trim()), Clean(text)));
        }
        return cues;
    }

    /// <summary>"1:02:03.45", "01:02:03,450", "02:03.450" → saniye.</summary>
    public static double ParseTime(string value)
    {
        var parts = value.Trim().Replace(',', '.').Split(':');
        double seconds = 0;
        foreach (var part in parts)
            seconds = seconds * 60 + double.Parse(part, NumberStyles.Float, CultureInfo.InvariantCulture);
        return seconds;
    }

    private static string Clean(string text)
    {
        text = HtmlTag().Replace(text, "");
        text = WebUtility.HtmlDecode(text);
        return Spaces().Replace(text, " ").Trim();
    }

    /// <summary>
    /// YouTube'un otomatik altyazısında her satır bir öncekinin son satırını tekrar eder ("yuvarlanan" altyazı);
    /// tekrarlanan baş kısım atılır, çok kısa ara satırlar düşer.
    /// </summary>
    private static List<SubtitleCue> RemoveRollingDuplicates(List<SubtitleCue> cues)
    {
        var result = new List<SubtitleCue>();
        foreach (var cue in cues)
        {
            if (cue.End - cue.Start < 0.05) continue;
            var text = cue.Text;
            if (result.Count > 0)
            {
                var previous = result[^1].Text;
                if (text == previous) continue;
                if (text.StartsWith(previous + " ", StringComparison.Ordinal)) text = text[(previous.Length + 1)..];
            }
            result.Add(cue with { Text = text });
        }
        return result;
    }

    /// <summary>
    /// YouTube'un otomatik altyazısındaki kelime zamanları: "kelime&lt;00:00:15.000&gt;&lt;c&gt; sonraki&lt;/c&gt;".
    /// Varsa kelime başına gerçek zaman verir (tahmin gerekmez); yoksa boş liste.
    /// </summary>
    public static List<SubtitleWord> ParseTimedWords(string content)
    {
        content = content.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
        var words = new List<SubtitleWord>();
        foreach (var block in content.Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = block.Split('\n');
            var timeIndex = Array.FindIndex(lines, l => l.Contains("-->", StringComparison.Ordinal));
            if (timeIndex < 0) continue;
            var match = CueTime().Match(lines[timeIndex]);
            if (!match.Success) continue;
            var cueStart = ParseTime(match.Groups[1].Value);
            var cueEnd = ParseTime(match.Groups[2].Value);
            foreach (var line in lines.Skip(timeIndex + 1).Where(l => InlineTime().IsMatch(l)))
            {
                // Satır: ilk kelime (zamanı satırın başı), sonra her "<zaman>" ardından gelen kelime.
                var pieces = InlineTime().Split(line);
                var lineWords = new List<(double Start, string Text)>();
                var start = cueStart;
                for (var i = 0; i < pieces.Length; i++)
                {
                    if (i % 2 == 1) { start = ParseTime(pieces[i]); continue; }
                    foreach (var w in SubtitleLine.SplitWords(Clean(pieces[i]))) lineWords.Add((start, w));
                }
                for (var i = 0; i < lineWords.Count; i++)
                {
                    var end = i + 1 < lineWords.Count ? lineWords[i + 1].Start : cueEnd;
                    if (end > lineWords[i].Start) words.Add(new SubtitleWord(lineWords[i].Text, lineWords[i].Start, end));
                }
            }
        }
        return words;
    }

    /// <summary>
    /// Altyazı dosyasının içeriğini kesitin belgesine çevirir. Kelime zamanları varsa onlar, yoksa satırlar kullanılır.
    /// <paramref name="wholeSource"/>: dosya kaynağın tamamına mı ait (null = satırların süresine bakıp karar ver).
    /// </summary>
    public static SubtitleImportResult Import(string content, double clipStart, double clipDuration,
        IReadOnlyList<CorrectionRule>? corrections = null, bool? wholeSource = null)
    {
        var timed = ParseTimedWords(content);
        if (timed.Count == 0) return ToDocument(Parse(content), clipStart, clipDuration, corrections, wholeSource);

        var trimmed = clipStart > 0 && (wholeSource ?? timed.Max(w => w.End) > clipDuration + 1);
        var offset = trimmed ? clipStart : 0;
        var words = ClipWords(timed, offset, clipDuration);
        if (corrections is { Count: > 0 }) words = TextCorrections.Apply(words, corrections);
        return new SubtitleImportResult(new SubtitleDocument { Lines = WordGrouper.Group(words) }, trimmed, EstimatedTimes: false);
    }

    /// <summary>
    /// Kelimeleri kesitin zamanına kaydırır. Kesit başlamadan önce söylenmeye başlanan ya da kesit bitmek üzereyken başlayan
    /// kelimeler atılır (yarım kelime altyazıda görünmesin); kalanların zamanı kesitin içine sığdırılır.
    /// </summary>
    private static List<SubtitleWord> ClipWords(IEnumerable<SubtitleWord> words, double offset, double clipDuration) =>
        words
            .Select(w => (Word: w, Start: w.Start - offset, End: w.End - offset))
            .Where(x => x.Start >= -0.05 && x.Start < clipDuration - 0.1)
            .Select(x => new SubtitleWord(x.Word.Text, Math.Round(Math.Max(0, x.Start), 3), Math.Round(Math.Min(clipDuration, x.End), 3)))
            .Where(w => w.End - w.Start > 0.02)
            .ToList();

    /// <summary>
    /// Satırları kesite göre belgeye çevirir. Dosya kaynağın tamamına aitse (satırlar kesitin süresini açıkça aşıyorsa)
    /// kesitin başlangıcı kadar kaydırılıp yalnızca kesitin aralığı alınır.
    /// </summary>
    public static SubtitleImportResult ToDocument(IReadOnlyList<SubtitleCue> cues, double clipStart, double clipDuration,
        IReadOnlyList<CorrectionRule>? corrections = null, bool? wholeSource = null)
    {
        var trimmed = clipStart > 0 && cues.Count > 0 && (wholeSource ?? cues.Max(c => c.End) > clipDuration + 1);
        var offset = trimmed ? clipStart : 0;

        var lines = new List<SubtitleLine>();
        foreach (var cue in cues)
        {
            // Zamanlar satırın kendi süresine göre tahmin edilir, sonra kesite göre kırpılır.
            var words = ClipWords(EstimateWords(cue.Text, cue.Start, cue.End), offset, clipDuration);
            if (words.Count == 0) continue;
            if (corrections is { Count: > 0 }) words = TextCorrections.Apply(words, corrections);
            lines.AddRange(WordGrouper.Group(words));
        }
        return new SubtitleImportResult(new SubtitleDocument { Lines = lines }, trimmed, EstimatedTimes: true);
    }

    /// <summary>Satırın süresini kelimelere harf sayısına göre paylaştırır.</summary>
    public static List<SubtitleWord> EstimateWords(string text, double start, double end)
    {
        var parts = SubtitleLine.SplitWords(text);
        if (parts.Count == 0) return [];
        var total = parts.Sum(p => p.Length + 1.0);
        var t = start;
        var words = new List<SubtitleWord>(parts.Count);
        foreach (var part in parts)
        {
            var span = (end - start) * (part.Length + 1) / total;
            words.Add(new SubtitleWord(part, Math.Round(t, 3), Math.Round(t + span, 3)));
            t += span;
        }
        words[^1].End = Math.Round(end, 3);
        return words;
    }

    static SubtitleImport() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

    public static string ReadText(string path)
    {
        var bytes = File.ReadAllBytes(path);
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            // Eski Türkçe altyazı dosyaları çoğu zaman Windows-1254'tür.
            return Encoding.GetEncoding(1254).GetString(bytes);
        }
    }

    [GeneratedRegex(@"((?:\d+:)?\d{1,2}:\d{2}[.,]\d{1,3})\s*-->\s*((?:\d+:)?\d{1,2}:\d{2}[.,]\d{1,3})")]
    private static partial Regex CueTime();

    [GeneratedRegex(@"<((?:\d+:)?\d{1,2}:\d{2}\.\d{3})>")]
    private static partial Regex InlineTime();

    [GeneratedRegex(@"<[^>]*>")]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex AssTag();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
