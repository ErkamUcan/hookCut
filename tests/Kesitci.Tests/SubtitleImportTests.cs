using Kesitci.Core.Subtitles;

namespace Kesitci.Tests;

public class SubtitleImportTests
{
    private const string Srt = "1\n00:00:01,000 --> 00:00:03,500\n<i>Tevhid bilmek değil,</i>\nbirlemektir.\n\n2\n00:00:04,000 --> 00:00:05,000\nAllah &amp; Resulullah\n";

    [Fact]
    public void Srt_lines_and_tags_are_cleaned()
    {
        var cues = SubtitleImport.Parse(Srt);
        Assert.Equal(2, cues.Count);
        Assert.Equal("Tevhid bilmek değil, birlemektir.", cues[0].Text);
        Assert.Equal(1, cues[0].Start);
        Assert.Equal(3.5, cues[0].End);
        Assert.Equal("Allah & Resulullah", cues[1].Text);
    }

    [Fact]
    public void Vtt_without_hours_and_with_cue_settings()
    {
        var cues = SubtitleImport.Parse("WEBVTT\n\n01:02.500 --> 01:04.000 align:start position:0%\nSabır imanın yarısıdır\n");
        Assert.Single(cues);
        Assert.Equal(62.5, cues[0].Start);
    }

    [Fact]
    public void Ass_dialogue_text_keeps_commas_and_drops_tags()
    {
        const string ass = "[Script Info]\nPlayResX: 1080\n\n[Events]\nFormat: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text\n" +
                           "Dialogue: 0,0:00:01.00,0:00:02.50,Ana,,0,0,0,,{\\c&H00FFFF&}Sabır,{\\r} imanın\\Nyarısıdır\n";
        var cue = Assert.Single(SubtitleImport.Parse(ass));
        Assert.Equal("Sabır, imanın yarısıdır", cue.Text);
        Assert.Equal(2.5, cue.End);
    }

    [Fact]
    public void Long_lines_are_split_into_short_shorts_lines_with_estimated_word_times()
    {
        var doc = SubtitleImport.Import(Srt, 0, 10).Document;
        Assert.All(doc.Lines, l => Assert.True(l.Words.Count <= WordGrouper.MaxWords));
        var words = doc.Lines.SelectMany(l => l.Words).ToList();
        Assert.Equal("Tevhid", words[0].Text);
        Assert.Equal(1, words[0].Start);
        Assert.True(words.Zip(words.Skip(1)).All(p => p.First.End <= p.Second.Start + 1e-6));
    }

    [Fact]
    public void Whole_video_subtitles_are_trimmed_to_the_clip()
    {
        // Kesit 60. saniyeden başlıyor, 5 sn sürüyor; dosya videonun tamamına ait.
        const string srt = "1\n00:00:10,000 --> 00:00:12,000\nönce\n\n2\n00:01:01,000 --> 00:01:03,000\niçeride\n\n3\n00:02:00,000 --> 00:02:02,000\nsonra\n";
        var result = SubtitleImport.Import(srt, 60, 5);
        Assert.True(result.TrimmedToClip);
        var word = Assert.Single(result.Document.Lines.SelectMany(l => l.Words));
        Assert.Equal("içeride", word.Text);
        Assert.Equal(1, word.Start, 3);
    }

    [Fact]
    public void Clip_own_subtitles_are_not_shifted()
    {
        var result = SubtitleImport.Import(Srt, 60, 10);
        Assert.False(result.TrimmedToClip);
        Assert.Equal(1, result.Document.Lines[0].Start);
    }

    [Fact]
    public void Youtube_auto_captions_give_real_word_times_without_duplicates()
    {
        const string vtt = "WEBVTT\nKind: captions\nLanguage: tr\n\n" +
            "00:00:14.800 --> 00:00:16.790 align:start position:0%\n \nAllah<00:00:15.000><c> bugün</c><00:00:15.300><c> burada</c>\n\n" +
            "00:00:16.790 --> 00:00:16.800 align:start position:0%\nAllah bugün burada\n \n\n" +
            "00:00:16.800 --> 00:00:19.590 align:start position:0%\nAllah bugün burada\ndünyada<00:00:17.300><c> İslam</c>\n";
        var doc = SubtitleImport.Import(vtt, 0, 30).Document;
        var words = doc.Lines.SelectMany(l => l.Words).Select(w => (w.Text, w.Start)).ToList();
        Assert.Equal([("Allah", 14.8), ("bugün", 15.0), ("burada", 15.3), ("dünyada", 16.8), ("İslam", 17.3)], words);
    }

    [Fact]
    public void Corrections_are_applied_to_imported_words()
    {
        var rules = TextCorrections.Parse("resulullah => Resulullah");
        var doc = SubtitleImport.Import("1\n00:00:01,000 --> 00:00:02,000\nresulullah\n", 0, 5, rules).Document;
        Assert.Equal("Resulullah", doc.Lines[0].Words[0].Text);
    }
}

public class SubtitleImportTrimTests
{
    [Fact]
    public void Words_spoken_before_the_clip_starts_are_dropped()
    {
        // "önce" kesit (60. sn) başlamadan söyleniyor, satırın sonu kesite taşsa bile alınmaz.
        const string vtt = "WEBVTT\n\n00:00:59.000 --> 00:01:01.500\nönce<00:01:00.500><c> içeride</c>\n\n00:01:30.000 --> 00:01:31.000\nsonra\n";
        var result = SubtitleImport.Import(vtt, 60, 5);
        Assert.False(result.EstimatedTimes);
        var word = Assert.Single(result.Document.Lines.SelectMany(l => l.Words));
        Assert.Equal("içeride", word.Text);
        Assert.Equal(0.5, word.Start, 3);
    }
}
