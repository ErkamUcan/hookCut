using System.Globalization;

namespace Kesitci.Core.Subtitles;

public sealed record CorrectionRule(IReadOnlyList<string> Wrong, IReadOnlyList<string> Right);

/// <summary>
/// duzeltmeler.txt: her satırda "yanlış => doğru". Transkripsiyondan sonra kelime dizileri üzerinde uygulanır;
/// büyük/küçük harf ve kelimeye yapışık noktalama göz ardı edilerek eşleşir.
/// </summary>
public static class TextCorrections
{
    public const string Separator = "=>";
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private const string Punctuation = ".,!?;:…\"'“”‘’()«»";

    public static List<CorrectionRule> Parse(string text)
    {
        var rules = new List<CorrectionRule>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var index = line.IndexOf(Separator, StringComparison.Ordinal);
            if (index <= 0) continue;

            var wrong = SubtitleLine.SplitWords(line[..index]);
            var right = SubtitleLine.SplitWords(line[(index + Separator.Length)..]);
            if (wrong.Count == 0 || right.Count == 0) continue;
            rules.Add(new CorrectionRule(wrong, right));
        }
        return rules;
    }

    public static string FormatRule(string wrong, string right) => $"{wrong.Trim()} {Separator} {right.Trim()}";

    /// <summary>Kuralları sırayla uygular; uzun (çok kelimeli) kurallar önce denenir.</summary>
    public static List<SubtitleWord> Apply(IReadOnlyList<SubtitleWord> words, IReadOnlyList<CorrectionRule> rules)
    {
        var result = words.Select(w => new SubtitleWord(w.Text, w.Start, w.End) { Emphasized = w.Emphasized }).ToList();
        foreach (var rule in rules.OrderByDescending(r => r.Wrong.Count))
        {
            for (var i = 0; i + rule.Wrong.Count <= result.Count; i++)
            {
                if (!Matches(result, i, rule.Wrong)) continue;

                var first = result[i];
                var last = result[i + rule.Wrong.Count - 1];
                var replacement = BuildReplacement(rule.Right, first, last);
                result.RemoveRange(i, rule.Wrong.Count);
                result.InsertRange(i, replacement);
                i += replacement.Count - 1;
            }
        }
        return result;
    }

    private static bool Matches(List<SubtitleWord> words, int start, IReadOnlyList<string> pattern)
    {
        for (var j = 0; j < pattern.Count; j++)
            if (Normalize(words[start + j].Text) != Normalize(pattern[j])) return false;
        return true;
    }

    private static List<SubtitleWord> BuildReplacement(IReadOnlyList<string> right, SubtitleWord first, SubtitleWord last)
    {
        var (leading, _) = SplitPunctuation(first.Text);
        var (_, trailing) = SplitPunctuation(last.Text);
        var duration = (last.End - first.Start) / right.Count;

        var words = new List<SubtitleWord>(right.Count);
        for (var k = 0; k < right.Count; k++)
        {
            var text = right[k];
            if (k == 0) text = leading + text;
            if (k == right.Count - 1) text += trailing;
            words.Add(new SubtitleWord(text, first.Start + k * duration, first.Start + (k + 1) * duration)
            {
                Emphasized = first.Emphasized,
            });
        }
        words[^1].End = last.End;
        return words;
    }

    /// <summary>Karşılaştırma için: noktalamasız, Türkçe kurallarıyla küçük harf.</summary>
    public static string Normalize(string word) => word.Trim(Punctuation.ToCharArray()).ToLower(Turkish);

    private static (string Leading, string Trailing) SplitPunctuation(string word)
    {
        var core = word.Trim(Punctuation.ToCharArray());
        if (core.Length == 0) return ("", "");
        var start = word.IndexOf(core, StringComparison.Ordinal);
        return (word[..start], word[(start + core.Length)..]);
    }

    /// <summary>
    /// Kullanıcı bir satırda tek bir kelimeyi değiştirdiyse onu döndürür ("hep böyle düzelt" önerisi için).
    /// Noktalama ve büyük/küçük harf farkı değişiklik sayılmaz.
    /// </summary>
    public static (string Wrong, string Right)? FindSingleWordChange(IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        if (before.Count != after.Count) return null;
        (string, string)? change = null;
        for (var i = 0; i < before.Count; i++)
        {
            var a = Normalize(before[i]);
            var b = Normalize(after[i]);
            if (a == b) continue;
            if (change is not null || a.Length == 0 || b.Length == 0) return null;
            change = (before[i].Trim(Punctuation.ToCharArray()), after[i].Trim(Punctuation.ToCharArray()));
        }
        return change;
    }
}
