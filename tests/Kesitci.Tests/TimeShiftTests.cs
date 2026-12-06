using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class TimeShiftTests
{
    [Theory]
    [InlineData("13:39", 1, "13:40")]
    [InlineData("13:59", 1, "14:00")]
    [InlineData("13:39", -1, "13:38")]
    [InlineData("59:59", 1, "1:00:00")]
    [InlineData("1:00:00", -1, "59:59")]
    [InlineData("819", 5, "13:44")]
    [InlineData("13.39", 1, "13:40")]
    [InlineData("", 1, "0:01")]
    [InlineData("", -1, "0:00")]
    [InlineData("0:02", -5, "0:00")]
    [InlineData("anlamsız", 1, "0:01")]
    public void Shift_moves_time_and_never_goes_negative(string input, int delta, string expected) =>
        Assert.Equal(expected, TimeParser.Shift(input, delta));
}
