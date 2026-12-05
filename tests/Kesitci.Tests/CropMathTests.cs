using Kesitci.Core.Media;

namespace Kesitci.Tests;

public class CropMathTests
{
    [Fact]
    public void Foreground_width_for_1080p_at_1400()
    {
        // 1920 * 1400 / 1080 = 2488.9; ffmpeg "-2" en yakın çift sayıya yuvarlar → 2488.
        Assert.Equal(2488, CropMath.ForegroundWidth(1920, 1080, 1400));
        Assert.Equal(2488, CropMath.ForegroundWidth(3840, 2160, 1400));
    }

    [Fact]
    public void Center_crop_for_1080p()
    {
        Assert.Equal((2488 - 1080) / 2, CropMath.CenterCropX(1920, 1080, 1400));
    }

    [Fact]
    public void Face_position_is_used_and_clamped()
    {
        // s = 1400/1080; yüz x=1200 → 1555.6 - 540 = 1015.6 → 1016
        Assert.Equal(1016, CropMath.CropX(1200, 1920, 1080, 1400));
        Assert.Equal(0, CropMath.CropX(50, 1920, 1080, 1400));
        Assert.Equal(2488 - 1080, CropMath.CropX(1900, 1920, 1080, 1400));
    }

    [Fact]
    public void Effective_height_keeps_requested_value_for_wide_video()
    {
        Assert.Equal(1400, CropMath.EffectiveForegroundHeight(1920, 1080, 1400));
        Assert.Equal(1402, CropMath.EffectiveForegroundHeight(1920, 1080, 1401));
    }

    [Fact]
    public void Effective_height_grows_for_narrow_video()
    {
        var h = CropMath.EffectiveForegroundHeight(1080, 1920, 1400);
        Assert.True(CropMath.ForegroundWidth(1080, 1920, h) >= 1080);
        Assert.Equal(0, h % 2);
        Assert.Equal(0, CropMath.MaxCropX(CropMath.ForegroundWidth(1080, 1920, h)));
    }

    [Fact]
    public void Filter_matches_tested_command()
    {
        Assert.Equal(
            "[0:v]split[a][b];[a]scale=1080:1920:force_original_aspect_ratio=increase,crop=1080:1920,boxblur=25:2[bg];" +
            "[b]scale=-2:1400,crop=1080:1400:704:0[fg];[bg][fg]overlay=0:(H-h)/2",
            VerticalRenderService.BuildFilter(1400, 704));
    }

    [Theory]
    [InlineData("frame=  36 fps=5.9 q=29.0 size=256KiB time=00:00:30.00 bitrate=1850.8kbits/s", 50.0)]
    [InlineData("100.0%", 100.0)]
    [InlineData(" 42.3%", 42.3)]
    public void Parses_download_progress(string line, double expected)
    {
        Assert.Equal(expected, DownloadService.ParsePercent(line, 60)!.Value, 1);
    }

    [Theory]
    [InlineData("frame=150 time=N/A bitrate=N/A")]
    [InlineData("[youtube] Extracting URL")]
    public void Ignores_other_lines(string line)
    {
        Assert.Null(DownloadService.ParsePercent(line, 60));
    }
}
