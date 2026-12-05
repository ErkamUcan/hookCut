using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class YouTubeLinkTests
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=N6n2_Y4omto")]
    [InlineData("https://youtube.com/watch?v=N6n2_Y4omto&t=819s")]
    [InlineData("https://www.youtube.com/watch?v=N6n2_Y4omto&list=PL123&index=4")]
    [InlineData("https://www.youtube.com/watch?list=PL123&v=N6n2_Y4omto")]
    [InlineData("https://youtu.be/N6n2_Y4omto")]
    [InlineData("https://youtu.be/N6n2_Y4omto?t=819")]
    [InlineData("youtu.be/N6n2_Y4omto")]
    [InlineData("https://www.youtube.com/shorts/N6n2_Y4omto")]
    [InlineData("https://m.youtube.com/watch?v=N6n2_Y4omto")]
    [InlineData("https://www.youtube.com/live/N6n2_Y4omto?si=abc")]
    [InlineData("  https://www.youtube.com/watch?v=N6n2_Y4omto  ")]
    public void Normalizes_youtube_links(string text)
    {
        Assert.True(YouTubeLink.TryNormalize(text, out var url));
        Assert.Equal("https://www.youtube.com/watch?v=N6n2_Y4omto", url);
    }

    [Theory]
    [InlineData("")]
    [InlineData("merhaba")]
    [InlineData("https://vimeo.com/12345")]
    [InlineData("https://www.youtube.com/watch?v=short")]
    [InlineData("https://www.youtube.com/watch?v=N6n2_Y4omtoXX")]
    public void Rejects_other_text(string text)
    {
        Assert.False(YouTubeLink.TryNormalize(text, out _));
    }
}
