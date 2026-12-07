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
        // Kullanıcının test ettiği komut aynen korunur; katmanlar için yalnızca çıkış etiketi eklenir.
        Assert.Equal(
            "[0:v]split[a][b];[a]scale=1080:1920:force_original_aspect_ratio=increase,crop=1080:1920,boxblur=25:2[bg];" +
            "[b]scale=-2:1400,crop=1080:1400:704:0[fg];[bg][fg]overlay=0:(H-h)/2[v0];[v0]format=yuv420p[vout]",
            VerticalRenderService.BuildFilter(1400, 704));
    }

    [Fact]
    public void Layers_are_stacked_frame_logo_animation_then_subtitles()
    {
        var layers = new RenderLayers(
            new ImageOverlay(@"C:\Users\Erkam Uçan\çerçeve.png", OverlayPosition.TopLeft, 100),
            new ImageOverlay(@"C:\logo.png", OverlayPosition.TopRight, 22, 80),
            [new AnimationOverlay(@"C:\anim\%03d.png", 30, 2, OverlayPosition.TopCenter, 50)]);
        var graph = RenderComposer.Build(1400, 0, layers, "altyazi.ass");

        Assert.Equal(["-i", @"C:\Users\Erkam Uçan\çerçeve.png", "-i", @"C:\logo.png", "-framerate", "30", "-i", @"C:\anim\%03d.png"],
            graph.ExtraInputs);
        // Yollar filtrenin içine girmez (Windows yol kaçışı sorunu yok).
        Assert.DoesNotContain(@"C:\", graph.Filter);
        Assert.Contains("[1:v]scale=1080:1920,format=rgba[l0];[v0][l0]overlay=0:0[v1]", graph.Filter);
        Assert.Contains("[2:v]scale=236:-1,format=rgba,colorchannelmixer=aa=0.8[l1];[v1][l1]overlay=W-w-50:90[v2]", graph.Filter);
        Assert.Contains("setpts=PTS+2/TB[l2];[v2][l2]overlay=(W-w)/2:90:eof_action=pass[v3]", graph.Filter);
        Assert.EndsWith("[v3]ass=altyazi.ass:fontsdir=fonts,format=yuv420p[vout]", graph.Filter);
    }

    [Fact]
    public void Preview_scale_shrinks_whole_graph_not_just_output()
    {
        // Önizleme baştan 540x960 çizilir (hızlı); kadraj, kenar boşlukları ve logo genişliği aynı oranda küçülür.
        var layers = new RenderLayers(Logo: new ImageOverlay(@"C:\logo.png", OverlayPosition.TopRight, 22));
        var graph = RenderComposer.Build(1400, 704, layers, "altyazi.ass", RenderComposer.PreviewScale);

        Assert.StartsWith("[0:v]split[a][b];[a]scale=540:960:force_original_aspect_ratio=increase,crop=540:960,boxblur=12:2[bg];" +
            "[b]scale=-2:700,crop=540:700:352:0[fg]", graph.Filter);
        Assert.Contains("[1:v]scale=118:-1,format=rgba[l0];[v0][l0]overlay=W-w-25:45[v1]", graph.Filter);
        Assert.EndsWith("[v1]ass=altyazi.ass:fontsdir=fonts,format=yuv420p[vout]", graph.Filter);
    }

    [Theory]
    [InlineData(SubscribeTiming.Start, 60, new[] { 2.0 })]
    [InlineData(SubscribeTiming.End, 60, new[] { 56.5 })]
    [InlineData(SubscribeTiming.Both, 60, new[] { 2.0, 56.5 })]
    [InlineData(SubscribeTiming.Both, 6, new[] { 2.0 })] // kısa videoda iki kez gösterilmez (çakışır)
    [InlineData(SubscribeTiming.Start, 3, new[] { 0.0 })]
    public void Subscribe_times(SubscribeTiming timing, double video, double[] expected) =>
        Assert.Equal(expected, SubscribeSchedule.StartTimes(timing, video, 3.0));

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
