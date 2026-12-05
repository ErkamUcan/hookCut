using System.Text;
using System.Text.RegularExpressions;

namespace Kesitci.Core.Text;

public static partial class FileNameSanitizer
{
    private const string InvalidChars = "?:\"/\\*<>|";
    private const int MaxLength = 150;

    /// <summary>Windows'ta geçersiz karakterleri temizler, boşlukları sadeleştirir, sondaki nokta/boşlukları atar.</summary>
    public static string Sanitize(string name)
    {
        var sb = new StringBuilder(name.Length);
        foreach (var c in name)
            sb.Append(InvalidChars.Contains(c) || char.IsControl(c) ? ' ' : c);

        var result = MultiSpaceRegex().Replace(sb.ToString(), " ").Trim();
        if (result.Length > MaxLength) result = result[..MaxLength];
        return result.TrimEnd('.', ' ');
    }

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MultiSpaceRegex();
}
