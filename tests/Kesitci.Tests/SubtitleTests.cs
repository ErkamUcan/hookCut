using Kesitci.Core.Subtitles;

namespace Kesitci.Tests;

public class WordGrouperTests
{
    private static List<SubtitleWord> Words(params string[] texts) =>
        texts.Select((t, i) => new SubtitleWord(t, i * 0.5, i * 0.5 + 0.4)).ToList();

    [Fact]
    public void Groups_at_most_four_words_and_eighteen_chars()
    {
        var lines = WordGrouper.Group(Words("Bu", "adamların", "çoğu", "muhtemelen", "peygamber", "gibi", "yatıyor"));
        Assert.All(lines, l => Assert.True(l.Words.Count <= WordGrouper.MaxWords));
        Assert.All(lines, l => Assert.True(l.Text.Length <= WordGrouper.MaxChars || l.Words.Count == 1));
        Assert.Equal("Bu adamların çoğu", lines[0].Text);
    }

    [Fact]
    public void Breaks_after_sentence_end()
    {
        var lines = WordGrouper.Group(Words("150", "yıldır.", "Bizim", "oturmamız"));
        Assert.Equal("150 yıldır.", lines[0].Text);
        Assert.Equal("Bizim oturmamız", lines[1].Text);
    }

    [Fact]
    public void Breaks_on_long_pause()
    {
        var words = new List<SubtitleWord> { new("Şimdi", 0, 0.4), new("bakın", 2.0, 2.4) };
        Assert.Equal(2, WordGrouper.Group(words).Count);
    }

    [Fact]
    public void Line_times_come_from_words()
    {
        var line = WordGrouper.Group(Words("Tevhid", "bilmek"))[0];
        Assert.Equal(0, line.Start);
        Assert.Equal(0.9, line.End, 3);
    }

    [Fact]
    public void Very_long_word_stays_alone()
    {
        var lines = WordGrouper.Group(Words("aleyhissalatüvesselamlarımızla", "gibi"));
        Assert.Equal("aleyhissalatüvesselamlarımızla", lines[0].Text);
    }
}

public class SubtitleLineTests
{
    [Fact]
    public void Same_word_count_keeps_times_and_emphasis()
    {
        var line = SubtitleLine.FromWords([new("tevit", 1, 1.5) { Emphasized = true }, new("bilmek", 1.5, 2)]);
        line.SetText("tevhid bilmek");
        Assert.Equal("tevhid", line.Words[0].Text);
        Assert.Equal(1, line.Words[0].Start);
        Assert.True(line.Words[0].Emphasized);
    }

    [Fact]
    public void Different_word_count_spreads_time_over_line()
    {
        var line = SubtitleLine.FromWords([new("hadi", 0, 1), new("gecdik", 1, 2)]);
        line.SetText("hadi bizi geçtik");
        Assert.Equal(3, line.Words.Count);
        Assert.Equal(0, line.Words[0].Start);
        Assert.Equal(2, line.Words[^1].End);
        Assert.True(line.Words[1].Start >= line.Words[0].End - 0.001);
    }

    [Fact]
    public void Empty_text_removes_words()
    {
        var line = SubtitleLine.FromWords([new("ee", 0, 1)]);
        line.SetText("   ");
        Assert.Empty(line.Words);
    }
}

public class TextCorrectionsTests
{
    [Fact]
    public void Parses_rules_and_skips_comments()
    {
        var rules = TextCorrections.Parse("# açıklama\ntevit => tevhid\n\nebu talib => Ebu Talip\nbozuk satır\n");
        Assert.Equal(2, rules.Count);
        Assert.Equal(["ebu", "talib"], rules[1].Wrong);
    }

    [Fact]
    public void Replaces_word_ignoring_case_and_keeping_punctuation()
    {
        var words = new List<SubtitleWord> { new("Tevit,", 0, 1), new("bilmek", 1, 2) };
        var result = TextCorrections.Apply(words, TextCorrections.Parse("tevit => tevhid"));
        Assert.Equal("tevhid,", result[0].Text);
        Assert.Equal("bilmek", result[1].Text);
    }

    [Fact]
    public void Turkish_dotted_i_matches()
    {
        var words = new List<SubtitleWord> { new("İhlas", 0, 1) };
        var result = TextCorrections.Apply(words, TextCorrections.Parse("ihlas => İhlâs"));
        Assert.Equal("İhlâs", result[0].Text);
    }

    [Fact]
    public void Multi_word_rule_merges_times()
    {
        var words = new List<SubtitleWord> { new("ebu", 0, 0.5), new("talib.", 0.5, 1.2), new("dedi", 1.2, 1.5) };
        var result = TextCorrections.Apply(words, TextCorrections.Parse("ebu talib => Ebu Talip"));
        Assert.Equal(["Ebu", "Talip.", "dedi"], result.Select(w => w.Text));
        Assert.Equal(0, result[0].Start);
        Assert.Equal(1.2, result[1].End, 3);
    }

    [Fact]
    public void Single_word_change_is_detected()
    {
        Assert.Equal(("tevit", "tevhid"), TextCorrections.FindSingleWordChange(["Bu", "tevit."], ["Bu", "tevhid."]));
        Assert.Null(TextCorrections.FindSingleWordChange(["Bu", "tevit"], ["bu", "tevit."]));
        Assert.Null(TextCorrections.FindSingleWordChange(["a", "b"], ["c", "d"]));
        Assert.Null(TextCorrections.FindSingleWordChange(["a"], ["a", "b"]));
    }
}

public class AssBuilderTests
{
    private static SubtitleDocument Doc(params SubtitleLine[] lines) => new() { Lines = [.. lines] };

    [Fact]
    public void Colors_are_converted_to_ass_bgr()
    {
        Assert.Equal("&H0000D4FF", AssColor.FromHex("#FFD400"));
        Assert.Equal("&H80FFFFFF", AssColor.FromHex("#FFFFFF", 0x80));
    }

    [Theory]
    [InlineData(0, "0:00:00.00")]
    [InlineData(61.234, "0:01:01.23")]
    [InlineData(3725.5, "1:02:05.50")]
    public void Time_format(double seconds, string expected) => Assert.Equal(expected, AssBuilder.Time(seconds));

    [Fact]
    public void Highlight_creates_one_event_per_word_with_current_word_colored()
    {
        var line = SubtitleLine.FromWords([new("Tevhid", 0, 0.5), new("bilmek", 0.5, 1)]);
        var ass = AssBuilder.Build(Doc(line), new SubtitleStyle());
        var events = ass.Split('\n').Where(l => l.StartsWith("Dialogue:")).ToList();
        Assert.Equal(2, events.Count);
        Assert.Contains("{\\c&H0000D4FF&}Tevhid{\\r} bilmek", events[0]);
        Assert.Contains("Tevhid {\\c&H0000D4FF&}bilmek{\\r}", events[1]);
    }

    [Fact]
    public void Turkish_text_and_uppercase_with_dotted_i()
    {
        var line = SubtitleLine.FromWords([new("iman", 0, 1)]);
        var ass = AssBuilder.Build(Doc(line), new SubtitleStyle { Uppercase = true, HighlightCurrentWord = false });
        Assert.Contains(",İMAN", ass);
    }

    [Fact]
    public void Hidden_lines_are_skipped_and_arabic_line_uses_arabic_style_with_meaning()
    {
        var hidden = SubtitleLine.FromWords([new("gizli", 0, 1)]);
        hidden.Hidden = true;
        var arabic = SubtitleLine.FromWords([new("bismillah", 1, 3)]);
        arabic.IsArabic = true;
        arabic.ArabicText = "بِسْمِ اللّٰهِ";
        arabic.Meaning = "Allah'ın adıyla";

        var ass = AssBuilder.Build(Doc(hidden, arabic), new SubtitleStyle());
        Assert.DoesNotContain("gizli", ass);
        Assert.Contains(",Arapca,,0,0,0,,بِسْمِ اللّٰهِ\\N{\\rMeal}Allah'ın adıyla", ass);
        Assert.Contains("Style: Arapca,Amiri,", ass);
    }

    [Fact]
    public void Emphasized_word_stays_colored_and_bigger()
    {
        var line = SubtitleLine.FromWords([new("tevhid", 0, 1) { Emphasized = true }, new("bilmek", 1, 2)]);
        var ass = AssBuilder.Build(Doc(line), new SubtitleStyle { HighlightCurrentWord = false });
        Assert.Contains("{\\c&H0000D4FF&\\fscx115\\fscy115}tevhid{\\r} bilmek", ass);
    }

    [Fact]
    public void Braces_and_backslashes_cannot_inject_tags()
    {
        Assert.Equal("(\\b1)", AssBuilder.Escape("{\\b1}").Replace('/', '\\'));
        Assert.DoesNotContain("{", AssBuilder.Escape("a{b}c"));
    }

    [Fact]
    public void Short_gap_bridges_to_next_line()
    {
        var a = SubtitleLine.FromWords([new("bir", 0, 1)]);
        var b = SubtitleLine.FromWords([new("iki", 1.2, 2)]);
        var ass = AssBuilder.Build(Doc(a, b), new SubtitleStyle { HighlightCurrentWord = false });
        Assert.Contains("Dialogue: 0,0:00:00.00,0:00:01.20,Ana", ass);
    }

    [Fact]
    public void Out_of_range_style_is_clamped()
    {
        var style = new SubtitleStyle { Size = 5, Position = 0, Font = "yok", HighlightColor = "sarı" }.Normalized();
        Assert.Equal(SubtitleStyle.MinSize, style.Size);
        Assert.Equal(SubtitleStyle.MinPosition, style.Position);
        Assert.Equal("montserrat", style.Font);
        Assert.Equal("#FFD400", style.HighlightColor);
    }
}

public class SrtBuilderTests
{
    [Fact]
    public void Builds_numbered_blocks_without_hidden_lines()
    {
        var a = SubtitleLine.FromWords([new("Tevhid", 0, 0.5), new("bilmek", 0.5, 1.25)]);
        var hidden = SubtitleLine.FromWords([new("gizli", 2, 3)]);
        hidden.Hidden = true;
        var srt = SrtBuilder.Build(new SubtitleDocument { Lines = [a, hidden] });
        Assert.Equal("1\r\n00:00:00,000 --> 00:00:01,250\r\nTevhid bilmek\r\n\r\n".Replace("\r\n", Environment.NewLine), srt);
    }
}

public class SubtitleTermsTests
{
    [Fact]
    public void Prompt_joins_terms_and_is_limited()
    {
        Assert.Equal("tevhid, şirk.", SubtitleTerms.BuildPrompt(["tevhid", " şirk ", "", "tevhid"]));
        var many = Enumerable.Range(0, 500).Select(i => "terim" + i);
        Assert.True(SubtitleTerms.BuildPrompt(many).Length <= 601);
    }

    [Theory]
    [InlineData("[Müzik]", true)]
    [InlineData("(alkış)", true)]
    [InlineData("♪", true)]
    [InlineData("Tevhid", false)]
    [InlineData("150", false)]
    public void Noise_markers_are_detected(string text, bool noise) => Assert.Equal(noise, WhisperCli.IsNoise(text));

    [Fact]
    public void Document_round_trips_json_with_turkish_and_arabic()
    {
        var line = SubtitleLine.FromWords([new("ğüşıöç", 0, 1)]);
        line.IsArabic = true;
        line.ArabicText = "ﷺ";
        var json = new SubtitleDocument { Lines = [line] }.ToJson();
        Assert.Contains("ğüşıöç", json);
        var back = SubtitleDocument.FromJson(json)!;
        Assert.Equal("ﷺ", back.Lines[0].ArabicText);
        Assert.Equal("ğüşıöç", back.Lines[0].Text);
    }
}

public class WordTimingTests
{
    [Fact]
    public void Parses_ffmpeg_silencedetect_output()
    {
        var silences = WordTiming.ParseSilences(
        [
            "[silencedetect @ 0000] silence_start: 4.382937",
            "[silencedetect @ 0000] silence_end: 4.808063 | silence_duration: 0.425",
            "başka satır",
            "[silencedetect @ 0000] silence_start: -0.01",
            "[silencedetect @ 0000] silence_end: 0.2 | silence_duration: 0.21",
        ]);
        Assert.Equal([new Silence(4.382937, 4.808063), new Silence(0, 0.2)], silences);
    }

    [Fact]
    public void Leading_pause_is_trimmed_from_word_start()
    {
        // Whisper: "Bizim" 4.31–4.80, ama 4.38–4.81 arası sessizlik → kelime aslında ~4.8'de başlıyor.
        var words = new List<SubtitleWord> { new("yıldır.", 3.59, 4.31), new("Bizim", 4.31, 5.2) };
        var result = WordTiming.TrimLeadingSilence(words, [new Silence(4.38, 4.81)]);
        Assert.Equal(3.59, result[0].Start);
        Assert.Equal(4.81, result[1].Start);
        Assert.Equal(5.2, result[1].End);
    }

    [Fact]
    public void Word_never_becomes_empty_or_moves_back()
    {
        var words = new List<SubtitleWord> { new("Bu", 6.99, 7.1) };
        var result = WordTiming.TrimLeadingSilence(words, [new Silence(6.9, 7.5)]);
        Assert.True(result[0].End - result[0].Start >= 0.08 - 1e-9);
        Assert.True(result[0].Start >= 6.99);
    }

    [Fact]
    public void Silence_in_middle_of_word_is_ignored()
    {
        var words = new List<SubtitleWord> { new("muhtemelen", 8.0, 8.6) };
        var result = WordTiming.TrimLeadingSilence(words, [new Silence(8.3, 8.4)]);
        Assert.Equal(8.0, result[0].Start);
    }
}
