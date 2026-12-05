using System.Text.RegularExpressions;

namespace Kesitci.Core.Text;

public sealed record GeminiParseResult(bool IsValid, string? FileName, string? Error, string? Warning)
{
    public static GeminiParseResult Invalid(string error) => new(false, null, error, null);
}

/// <summary>Gemini'dan yapıştırılan şablonlu cevabı doğrular ve "Dosya Adı"nı çıkarır.</summary>
public static partial class GeminiTextParser
{
    private const string TitlesHeader = "Başlık Önerileri";
    private const string FileNameHeader = "Dosya Adı";

    /// <param name="clipCode">Bu kesitin kodu (ör. 1339_1439). Bilinmiyorsa boş.</param>
    public static GeminiParseResult Parse(string? text, string? clipCode)
    {
        if (string.IsNullOrWhiteSpace(text)) return GeminiParseResult.Invalid(Strings.GeminiNotRecognized);

        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var headers = lines.Select(CleanHeaderLine).ToArray();

        if (!headers.Any(h => h.Contains(TitlesHeader, StringComparison.OrdinalIgnoreCase)))
            return GeminiParseResult.Invalid(Strings.GeminiNotRecognized);

        var headerIndex = Array.FindLastIndex(headers, h => h.StartsWith(FileNameHeader, StringComparison.OrdinalIgnoreCase));
        if (headerIndex < 0) return GeminiParseResult.Invalid(Strings.GeminiNotRecognized);

        var rawName = ReadFileNameValue(headers[headerIndex][FileNameHeader.Length..], lines, headerIndex);
        var name = FileNameSanitizer.Sanitize(CleanValue(rawName));
        if (name.Length == 0) return GeminiParseResult.Invalid(Strings.GeminiFileNameMissing);

        if (string.IsNullOrEmpty(clipCode)) return new(true, name, null, null);

        if (StartsWithCode(name, clipCode)) return new(true, name, null, null);

        var otherCode = CodeRegex().Match(name);
        if (otherCode.Success)
            return new(true, name, null, string.Format(Strings.GeminiOtherClipWarning, otherCode.Value, clipCode));

        return new(true, $"{clipCode} - {name}", null, null);
    }

    private static string ReadFileNameValue(string headerRest, string[] lines, int headerIndex)
    {
        var sameLine = headerRest.TrimStart();
        if (sameLine.StartsWith(':'))
        {
            var value = sameLine[1..];
            if (CleanValue(value).Length > 0) return value;
        }

        for (var i = headerIndex + 1; i < lines.Length; i++)
            if (CleanValue(lines[i]).Length > 0)
                return lines[i];

        return "";
    }

    private static bool StartsWithCode(string name, string code) =>
        name.StartsWith(code, StringComparison.Ordinal) &&
        (name.Length == code.Length || !(char.IsAsciiDigit(name[code.Length]) || name[code.Length] == '_'));

    /// <summary>Başlık satırındaki markdown işaretlerini ve "1." gibi numaraları atar.</summary>
    private static string CleanHeaderLine(string line)
    {
        var cleaned = line.Replace("*", "").Replace("#", "").Replace("`", "").Trim().TrimStart('>', '-', ' ');
        return HeaderNumberRegex().Replace(cleaned, "");
    }

    private static string CleanValue(string value)
    {
        var cleaned = value.Replace("*", "").Replace("#", "").Replace("`", "");
        cleaned = TrimDecorations(cleaned);
        if (cleaned.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
            cleaned = TrimDecorations(cleaned[..^4]);
        return cleaned;
    }

    private static string TrimDecorations(string value) =>
        value.Trim().Trim('_', '"', '\'', '“', '”', '‘', '’', '«', '»', '>', '-', ' ', '\t').Trim();

    [GeneratedRegex(@"^\d+_\d+")]
    private static partial Regex CodeRegex();

    [GeneratedRegex(@"^\d+[.)]\s*")]
    private static partial Regex HeaderNumberRegex();
}
