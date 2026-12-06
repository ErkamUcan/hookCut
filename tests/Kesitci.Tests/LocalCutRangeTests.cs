using Kesitci.Core;
using Kesitci.Core.Media;

namespace Kesitci.Tests;

public class LocalCutRangeTests
{
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(125.6); // 2:05.6

    [Fact]
    public void Empty_range_takes_whole_video()
    {
        var error = LocalCutRange.Resolve(null, null, Duration, out var start, out var end, out var toEnd);
        Assert.Null(error);
        Assert.Equal(TimeSpan.Zero, start);
        Assert.Equal(TimeSpan.FromSeconds(125), end);
        Assert.True(toEnd);
    }

    [Fact]
    public void Normal_range_is_kept()
    {
        var error = LocalCutRange.Resolve(TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(60), Duration, out var start, out var end, out var toEnd);
        Assert.Null(error);
        Assert.Equal(TimeSpan.FromSeconds(30), start);
        Assert.Equal(TimeSpan.FromSeconds(60), end);
        Assert.False(toEnd);
    }

    [Fact]
    public void End_past_video_is_clamped_to_end()
    {
        var error = LocalCutRange.Resolve(TimeSpan.FromSeconds(100), TimeSpan.FromMinutes(10), Duration, out _, out var end, out var toEnd);
        Assert.Null(error);
        Assert.Equal(TimeSpan.FromSeconds(125), end);
        Assert.True(toEnd);
    }

    [Fact]
    public void Only_end_starts_from_beginning()
    {
        var error = LocalCutRange.Resolve(null, TimeSpan.FromSeconds(20), Duration, out var start, out var end, out _);
        Assert.Null(error);
        Assert.Equal(TimeSpan.Zero, start);
        Assert.Equal(TimeSpan.FromSeconds(20), end);
    }

    [Fact]
    public void Start_after_video_end_is_error_with_length()
    {
        var error = LocalCutRange.Resolve(TimeSpan.FromMinutes(5), null, Duration, out _, out _, out _);
        Assert.Equal(string.Format(Strings.LocalStartAfterEnd, "2:05"), error);
    }

    [Fact]
    public void End_before_start_is_error()
    {
        var error = LocalCutRange.Resolve(TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(30), Duration, out _, out _, out _);
        Assert.Equal(Strings.EndBeforeStart, error);
    }
}
