using System.Text;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Subtitles;

/// <summary>
/// Kullanıcının düzenleyebildiği terimler.txt ve duzeltmeler.txt (%APPDATA%\Kesitci). Terimler Whisper'a ipucu olarak
/// verilir; düzeltmeler yazıya dökmeden sonra uygulanır.
/// </summary>
public sealed class SubtitleTerms(IAppLog log)
{
    public static readonly IReadOnlyList<string> DefaultTerms =
    [
        "Allah", "tevhid", "şirk", "ihlas", "iman", "Ebu Talip", "Resulullah", "sallallahu aleyhi ve sellem",
        "aleyhissalatü vesselam", "inşallah", "maşallah", "elhamdülillah", "sübhanallah", "sünnet", "ayet", "hadis",
        "sahabe", "Kur'an", "Peygamber", "ahiret", "takva", "tefsir", "Hz.",
    ];

    private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

    public static string TermsFile => Path.Combine(AppPaths.UserDataDir, "terimler.txt");
    public static string CorrectionsFile => Path.Combine(AppPaths.UserDataDir, "duzeltmeler.txt");

    /// <summary>Dosyalar yoksa varsayılanlarla oluşturur (kullanıcı Not Defteri'nde açabilsin diye).</summary>
    public void EnsureFiles()
    {
        try
        {
            Directory.CreateDirectory(AppPaths.UserDataDir);
            if (!File.Exists(TermsFile))
                File.WriteAllText(TermsFile,
                    "# Her satıra bir terim. Konuşmayı yazıya dökerken bunların doğru yazılmasına yardım eder.\n" +
                    string.Join('\n', DefaultTerms) + "\n", Utf8NoBom);
            if (!File.Exists(CorrectionsFile))
                File.WriteAllText(CorrectionsFile,
                    "# Her satıra bir düzeltme: yanlış => doğru\n# Örnek:\n# tevit => tevhid\n", Utf8NoBom);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Terim/düzeltme dosyaları oluşturulamadı.", ex);
        }
    }

    public IReadOnlyList<string> LoadTerms() =>
        ReadLines(TermsFile).Where(l => !l.StartsWith('#')).ToList() is { Count: > 0 } terms ? terms : DefaultTerms;

    public IReadOnlyList<CorrectionRule> LoadCorrections() => TextCorrections.Parse(string.Join('\n', ReadLines(CorrectionsFile)));

    public void AddTerm(string term) => Append(TermsFile, term.Trim());

    public void AddCorrection(string wrong, string right) => Append(CorrectionsFile, TextCorrections.FormatRule(wrong, right));

    /// <summary>Whisper'a verilecek ipucu: terimler virgülle, ~600 harfle sınırlı (modelin ipucu sınırı).</summary>
    public static string BuildPrompt(IEnumerable<string> terms)
    {
        var sb = new StringBuilder();
        foreach (var term in terms.Select(t => t.Trim()).Where(t => t.Length > 0).Distinct())
        {
            if (sb.Length + term.Length + 2 > 600) break;
            if (sb.Length > 0) sb.Append(", ");
            sb.Append(term);
        }
        return sb.Length > 0 ? sb + "." : "";
    }

    private IEnumerable<string> ReadLines(string file)
    {
        try
        {
            return File.Exists(file)
                ? File.ReadAllLines(file, Encoding.UTF8).Select(l => l.Trim()).Where(l => l.Length > 0).ToList()
                : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Okunamadı: " + file, ex);
            return [];
        }
    }

    private void Append(string file, string line)
    {
        if (line.Length == 0) return;
        EnsureFiles();
        try
        {
            var text = File.Exists(file) ? File.ReadAllText(file, Encoding.UTF8) : "";
            if (text.Length > 0 && !text.EndsWith('\n')) text += "\n";
            File.WriteAllText(file, text + line + "\n", Utf8NoBom);
            log.Info($"Eklendi ({Path.GetFileName(file)}): {line}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Yazılamadı: " + file, ex);
            throw new UserFacingException(Strings.TermsSaveFailed, ex);
        }
    }
}
