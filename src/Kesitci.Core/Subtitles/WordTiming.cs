using System.Globalization;
using System.Text.RegularExpressions;

namespace Kesitci.Core.Subtitles;

public sealed record Silence(double Start, double End);

/// <summary>
/// Whisper'ın kelime bitişleri isabetli, ama başlangıçlar önceki kelimenin bitişine yapışık geliyor: aradaki duraklama
/// sonraki kelimeye ekleniyor. ffmpeg silencedetect ile bulunan duraklamalar kelime başlarından kırpılır; böylece
/// vurgu ve satır, konuşma gerçekten başladığında görünür.
/// </summary>
public static partial class WordTiming
{
    /// <summary>ffmpeg silencedetect filtresinin ayarı (gürültülü kayıtlarda daha az duraklama bulunur, zararı yok).</summary>
    public const string SilenceFilter = "silencedetect=noise=-32dB:d=0.12";

    public static List<Silence> ParseSilences(IEnumerable<string> ffmpegLines)
    {
        var silences = new List<Silence>();
        double? start = null;
        foreach (var line in ffmpegLines)
        {
            var s = StartRegex().Match(line);
            if (s.Success) start = double.Parse(s.Groups[1].Value, CultureInfo.InvariantCulture);
            var e = EndRegex().Match(line);
            if (e.Success && start is { } from)
            {
                silences.Add(new Silence(Math.Max(0, from), double.Parse(e.Groups[1].Value, CultureInfo.InvariantCulture)));
                start = null;
            }
        }
        return silences;
    }

    public static List<SubtitleWord> TrimLeadingSilence(IReadOnlyList<SubtitleWord> words, IReadOnlyList<Silence> silences)
    {
        const double minWord = 0.08;
        var result = new List<SubtitleWord>(words.Count);
        foreach (var word in words)
        {
            var copy = new SubtitleWord(word.Text, word.Start, word.End) { Emphasized = word.Emphasized };
            // Kelimenin başında (ilk 0,15 sn içinde başlayan) ve kelimenin içine uzanan bir duraklama varsa kırp.
            var silence = silences.FirstOrDefault(s => s.Start <= word.Start + 0.15 && s.End > word.Start && s.Start < word.End);
            if (silence is not null) copy.Start = Math.Round(Math.Min(silence.End, word.End - minWord), 3);
            if (copy.Start < word.Start) copy.Start = word.Start;
            result.Add(copy);
        }
        return result;
    }

    [GeneratedRegex(@"silence_start:\s*(-?[0-9.]+)")]
    private static partial Regex StartRegex();

    [GeneratedRegex(@"silence_end:\s*([0-9.]+)")]
    private static partial Regex EndRegex();
}
