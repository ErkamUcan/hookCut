using System.Text.RegularExpressions;

namespace Kesitci.Core.Text;

/// <summary>gemini-prompt.txt dosyasından panoya kopyalanacak kısımları çıkarır.</summary>
public static partial class GeminiPrompt
{
    private const string StartMarker = "BURADAN İTİBAREN KOPYALA";
    private const string EndMarker = "KOPYALAMA BURADA BİTİYOR";
    private const string TagsPlaceholder = "[SABİT ETİKETLERİN]";
    private const string OptionalMarker = "İSTEĞE BAĞLI";

    /// <summary>İki işaret satırı arasındaki talimat; sabit etiketler yerine konmuş halde.</summary>
    public static string ExtractInstructions(string fileText, string? fixedTags)
    {
        var lines = fileText.Replace("\r\n", "\n").Split('\n');
        var start = Array.FindIndex(lines, l => l.Contains(StartMarker));
        var end = Array.FindIndex(lines, l => l.Contains(EndMarker));
        if (start < 0 || end <= start) throw new FormatException("gemini-prompt.txt işaret satırları bulunamadı.");

        var body = string.Join("\r\n", lines[(start + 1)..end]).Trim('\r', '\n');

        var tags = fixedTags?.Trim() ?? "";
        return tags.Length > 0
            ? body.Replace(TagsPlaceholder, tags)
            : body.Replace(TagsPlaceholder + " ", "").Replace(TagsPlaceholder, "");
    }

    /// <summary>Dosyanın sonundaki "İSTEĞE BAĞLI" bölümünde tırnak içinde verilen soru.</summary>
    public static string ExtractSuggestionQuestion(string fileText)
    {
        var optional = fileText.IndexOf(OptionalMarker, StringComparison.Ordinal);
        if (optional < 0) throw new FormatException("gemini-prompt.txt içinde İSTEĞE BAĞLI bölümü bulunamadı.");

        var match = QuotedRegex().Match(fileText, optional);
        if (!match.Success) throw new FormatException("İSTEĞE BAĞLI bölümünde tırnak içinde soru bulunamadı.");
        return match.Groups[1].Value.Trim();
    }

    [GeneratedRegex("\"([^\"]+)\"")]
    private static partial Regex QuotedRegex();
}
