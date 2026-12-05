using System.Text.RegularExpressions;

namespace Kesitci.Core.Text;

public static partial class YouTubeLink
{
    /// <summary>
    /// youtu.be, watch?v=, shorts/, live/, embed/ linklerinden video kimliğini alır ve
    /// &amp;t= / &amp;list= gibi ekleri atarak sade bir link döndürür.
    /// </summary>
    public static bool TryNormalize(string? text, out string url)
    {
        url = "";
        if (string.IsNullOrWhiteSpace(text)) return false;

        var match = LinkRegex().Match(text.Trim());
        if (!match.Success) return false;

        url = "https://www.youtube.com/watch?v=" + match.Groups["id"].Value;
        return true;
    }

    [GeneratedRegex(
        @"^(?:https?://)?(?:(?:www|m|music)\.)?(?:youtube\.com/(?:watch\?(?:.*&)?v=|shorts/|live/|embed/|v/)|youtu\.be/)(?<id>[A-Za-z0-9_-]{11})(?![A-Za-z0-9_-])",
        RegexOptions.IgnoreCase)]
    private static partial Regex LinkRegex();
}
