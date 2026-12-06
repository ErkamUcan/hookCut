namespace Kesitci.Core.Subtitles;

/// <summary>Kelimeleri ekranda birlikte görünecek kısa satırlara böler (Shorts tarzı: 2–4 kelime, ~18 harf).</summary>
public static class WordGrouper
{
    public const int MaxChars = 18;
    public const int MaxWords = 4;

    /// <summary>Konuşmada bu kadar sessizlik varsa yeni satıra geçilir (saniye).</summary>
    public const double PauseSeconds = 0.8;

    public static List<SubtitleLine> Group(IReadOnlyList<SubtitleWord> words)
    {
        var lines = new List<SubtitleLine>();
        var current = new List<SubtitleWord>();
        var chars = 0;

        foreach (var word in words)
        {
            if (current.Count > 0 && ShouldBreak(current, chars, word))
            {
                lines.Add(SubtitleLine.FromWords(current));
                current = [];
                chars = 0;
            }

            chars += (current.Count > 0 ? 1 : 0) + word.Text.Length;
            current.Add(word);
        }

        if (current.Count > 0) lines.Add(SubtitleLine.FromWords(current));
        return lines;
    }

    private static bool ShouldBreak(List<SubtitleWord> current, int chars, SubtitleWord next)
    {
        var previous = current[^1];
        if (current.Count >= MaxWords) return true;
        if (chars + 1 + next.Text.Length > MaxChars) return true;
        if (next.Start - previous.End > PauseSeconds) return true;
        if (EndsSentence(previous.Text)) return true;
        // Virgülde, satır zaten iki kelimeyi bulduysa bölmek okumayı kolaylaştırır.
        if (previous.Text.EndsWith(',') && current.Count >= 2) return true;
        return false;
    }

    private static bool EndsSentence(string word) =>
        word.EndsWith('.') || word.EndsWith('?') || word.EndsWith('!') || word.EndsWith('…') || word.EndsWith(':');
}
