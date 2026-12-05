using Kesitci.Core.Clips;
using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class TimeParserTests
{
    [Theory]
    [InlineData("13:39", 0, 13, 39)]
    [InlineData("13.39", 0, 13, 39)]
    [InlineData(" 13:39 ", 0, 13, 39)]
    [InlineData("1:02:10", 1, 2, 10)]
    [InlineData("1.02.10", 1, 2, 10)]
    [InlineData("819", 0, 13, 39)]
    [InlineData("0:45", 0, 0, 45)]
    [InlineData("75:10", 1, 15, 10)]
    public void Parses_valid_times(string text, int h, int m, int s)
    {
        Assert.True(TimeParser.TryParse(text, out var time));
        Assert.Equal(new TimeSpan(h, m, s), time);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("abc")]
    [InlineData("13:60")]
    [InlineData("1:60:00")]
    [InlineData("13::39")]
    [InlineData("1:2:3:4")]
    [InlineData("-5")]
    [InlineData("13:39-14:39")]
    public void Rejects_invalid_times(string? text)
    {
        Assert.False(TimeParser.TryParse(text, out _));
    }

    [Theory]
    [InlineData("13:39-14:39", "13:39", "14:39")]
    [InlineData("13:39 - 14:39", "13:39", "14:39")]
    [InlineData(" 1:02:10 – 1:03:00 ", "1:02:10", "1:03:00")]
    [InlineData("13.39-14.39", "13.39", "14.39")]
    public void Splits_ranges(string text, string start, string end)
    {
        Assert.True(TimeParser.TrySplitRange(text, out var s, out var e));
        Assert.Equal(start, s);
        Assert.Equal(end, e);
    }

    [Theory]
    [InlineData("13:39")]
    [InlineData("13:39-")]
    [InlineData("abc-def")]
    public void Does_not_split_non_ranges(string text)
    {
        Assert.False(TimeParser.TrySplitRange(text, out _, out _));
    }

    [Theory]
    [InlineData(0, 13, 39, "13:39", "1339")]
    [InlineData(1, 2, 10, "1:02:10", "10210")]
    [InlineData(0, 5, 3, "5:03", "503")]
    [InlineData(0, 0, 45, "0:45", "045")]
    public void Formats_and_builds_codes(int h, int m, int s, string formatted, string code)
    {
        var time = new TimeSpan(h, m, s);
        Assert.Equal(formatted, TimeParser.Format(time));
        Assert.Equal(code, TimeParser.ToCode(time));
        Assert.True(TimeParser.TryParseCode(code, out var back));
        Assert.Equal(time, back);
    }

    [Theory]
    [InlineData("13")]
    [InlineData("1370")]
    [InlineData("abc")]
    [InlineData("01339")]
    public void Rejects_invalid_codes(string code)
    {
        Assert.False(TimeParser.TryParseCode(code, out _));
    }

    [Fact]
    public void Builds_clip_code()
    {
        Assert.Equal("1339_1439", Clip.BuildCode(new TimeSpan(0, 13, 39), new TimeSpan(0, 14, 39)));
        Assert.Equal("10210_10300", Clip.BuildCode(new TimeSpan(1, 2, 10), new TimeSpan(1, 3, 0)));
    }
}
