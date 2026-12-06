using System.Globalization;
using System.Text;

namespace Kesitci.Core.Subtitles;

/// <summary>ffmpeg'in ass filtresiyle videoya yakılacak altyazı dosyasını üretir (1080x1920).</summary>
public static class AssBuilder
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>İki satır arasında bu kadar kısa boşluk varsa önceki satır ekranda kalır (titreme olmasın).</summary>
    private const double BridgeGap = 0.4;

    public static string Build(SubtitleDocument document, SubtitleStyle style)
    {
        style = style.Normalized();
        var font = SubtitleFonts.Find(style.Font);
        var sb = new StringBuilder();

        sb.AppendLine("[Script Info]");
        sb.AppendLine("ScriptType: v4.00+");
        sb.AppendLine("PlayResX: 1080");
        sb.AppendLine("PlayResY: 1920");
        sb.AppendLine("WrapStyle: 0");
        sb.AppendLine("ScaledBorderAndShadow: yes");
        sb.AppendLine();
        sb.AppendLine("[V4+ Styles]");
        sb.AppendLine("Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, " +
                      "Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding");

        var text = AssColor.FromHex(style.TextColor);
        // Kutulu stilde libass kutuyu OutlineColour ile boyar; diğerlerinde siyah kenarlık + hafif gölge.
        var (borderStyle, outline, shadow, outlineColour) = style.Box
            ? (3, 14, 0, "&H50000000")
            : (1, Math.Max(3, style.Size / 13), 2, "&H00000000");

        sb.AppendLine(StyleLine("Ana", font.AssName, style.Size, text, outlineColour, font.Bold, borderStyle, outline, shadow, style.Position));
        sb.AppendLine(StyleLine("Arapca", SubtitleFonts.Arabic.AssName, (int)(style.Size * 1.7), text, outlineColour,
            SubtitleFonts.Arabic.Bold, borderStyle, outline, shadow, style.Position));
        sb.AppendLine(StyleLine("Meal", font.AssName, (int)(style.Size * 0.7), text, outlineColour, font.Bold, borderStyle,
            Math.Max(2, outline * 2 / 3), shadow, style.Position));
        sb.AppendLine();
        sb.AppendLine("[Events]");
        sb.AppendLine("Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text");

        var highlight = AssColor.FromHex(style.HighlightColor);
        var lines = document.VisibleLines.OrderBy(l => l.Start).ToList();
        for (var i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            var end = LineEnd(line, i + 1 < lines.Count ? lines[i + 1] : null);
            if (end <= line.Start) continue;

            if (line.IsArabic)
            {
                var body = Escape(line.ArabicText);
                if (line.Meaning.Trim().Length > 0)
                    body = (body.Length > 0 ? body + "\\N" : "") + "{\\rMeal}" + Escape(line.Meaning);
                sb.AppendLine(Dialogue(line.Start, end, "Arapca", body));
                continue;
            }

            // Konuşma Arapça yazıya döküldüyse (dil ayarı) satır Arapça yazı tipiyle çizilir.
            var styleName = ContainsArabic(line.Text) ? "Arapca" : "Ana";

            if (!style.HighlightCurrentWord)
            {
                sb.AppendLine(Dialogue(line.Start, end, styleName, Compose(line, -1, style, highlight)));
                continue;
            }

            // O an söylenen kelime renkli: her kelime için satırın tamamını içeren ayrı bir olay.
            for (var w = 0; w < line.Words.Count; w++)
            {
                var from = w == 0 ? line.Start : line.Words[w].Start;
                var to = w == line.Words.Count - 1 ? end : line.Words[w + 1].Start;
                if (to <= from) continue;
                sb.AppendLine(Dialogue(from, to, styleName, Compose(line, w, style, highlight)));
            }
        }

        return sb.ToString();
    }

    private static double LineEnd(SubtitleLine line, SubtitleLine? next)
    {
        if (next is null) return line.End;
        if (next.Start < line.End) return next.Start;
        return next.Start - line.End < BridgeGap ? next.Start : line.End;
    }

    private static string Compose(SubtitleLine line, int current, SubtitleStyle style, string highlight)
    {
        var parts = new List<string>(line.Words.Count);
        for (var w = 0; w < line.Words.Count; w++)
        {
            var word = line.Words[w];
            var text = Escape(style.Uppercase && !ContainsArabic(word.Text) ? word.Text.ToUpper(Turkish) : word.Text);
            var tags = "";
            if (word.Emphasized) tags = $"\\c{highlight}&\\fscx115\\fscy115";
            else if (w == current) tags = $"\\c{highlight}&";
            parts.Add(tags.Length > 0 ? "{" + tags + "}" + text + "{\\r}" : text);
        }
        return string.Join(' ', parts);
    }

    public static bool ContainsArabic(string text) => text.Any(c => c is >= '\u0600' and <= '\u06FF' or >= '\uFB50' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFF');

    /// <summary>ASS'te özel anlamı olan karakterler metinden temizlenir.</summary>
    public static string Escape(string text) =>
        text.Replace('{', '(').Replace('}', ')').Replace('\\', '/').Replace("\r", "").Replace('\n', ' ').Trim();

    private static string StyleLine(string name, string fontName, int size, string primary, string outlineColour, bool bold,
        int borderStyle, int outline, int shadow, int marginV) =>
        $"Style: {name},{fontName},{size},{primary},{primary},{outlineColour},&H80000000,{(bold ? -1 : 0)},0,0,0,100,100,0," +
        $"0,{borderStyle},{outline},{shadow},2,60,60,{marginV},1";

    private static string Dialogue(double start, double end, string style, string text) =>
        $"Dialogue: 0,{Time(start)},{Time(end)},{style},,0,0,0,,{text}";

    /// <summary>ASS zaman biçimi: h:mm:ss.cc</summary>
    public static string Time(double seconds)
    {
        var cs = (long)Math.Round(Math.Max(0, seconds) * 100);
        return $"{cs / 360000}:{cs / 6000 % 60:00}:{cs / 100 % 60:00}.{cs % 100:00}";
    }
}

public static class SrtBuilder
{
    public static string Build(SubtitleDocument document)
    {
        var sb = new StringBuilder();
        var index = 1;
        foreach (var line in document.VisibleLines.OrderBy(l => l.Start))
        {
            var text = line.IsArabic
                ? string.Join("\n", new[] { line.ArabicText.Trim(), line.Meaning.Trim() }.Where(t => t.Length > 0))
                : line.Text;
            sb.AppendLine(index++.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine($"{Time(line.Start)} --> {Time(line.End)}");
            sb.AppendLine(text);
            sb.AppendLine();
        }
        return sb.ToString();
    }

    /// <summary>SRT zaman biçimi: hh:mm:ss,mmm</summary>
    public static string Time(double seconds)
    {
        var ms = (long)Math.Round(Math.Max(0, seconds) * 1000);
        return $"{ms / 3600000:00}:{ms / 60000 % 60:00}:{ms / 1000 % 60:00},{ms % 1000:000}";
    }
}
