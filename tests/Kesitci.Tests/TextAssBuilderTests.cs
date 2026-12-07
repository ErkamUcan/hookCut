using Kesitci.Core.Subtitles;
using Kesitci.Core.Texts;

namespace Kesitci.Tests;

public class TextAssBuilderTests
{
    [Fact]
    public void Font_metrics_measure_turkish_text()
    {
        var m = TextAssBuilder.Metrics(SubtitleFonts.Find("montserrat"));
        var wide = m.Measure("ŞŞŞŞ", 100);
        var narrow = m.Measure("ıııı", 100);
        Assert.True(wide > narrow * 2);
        Assert.True(m.Measure("İhlas", 100, spacing: 10) - m.Measure("İhlas", 100) is > 49.9 and < 50.1);
    }

    [Fact]
    public void No_text_means_no_layer() =>
        Assert.Null(TextAssBuilder.Build([new TextOverlay { Text = "   " }]));

    [Theory]
    [InlineData(TextAnimation.BlurIn)]
    [InlineData(TextAnimation.WordRise)]
    [InlineData(TextAnimation.MaskReveal)]
    [InlineData(TextAnimation.TrackingIn)]
    [InlineData(TextAnimation.Settle)]
    [InlineData(TextAnimation.Marker)]
    [InlineData(TextAnimation.CinemaTitle)]
    [InlineData(TextAnimation.LowerThird)]
    [InlineData(TextAnimation.LightSweep)]
    [InlineData(TextAnimation.Quote)]
    [InlineData(TextAnimation.Stamp)]
    public void Every_animation_produces_events_inside_its_time(TextAnimation animation)
    {
        var overlay = TextOverlay.Create(animation, start: 2);
        var ass = TextAssBuilder.Build([overlay])!;

        var events = ass.Split('\n').Where(l => l.StartsWith("Dialogue:")).ToList();
        Assert.NotEmpty(events);
        // Hiçbir olay yazının başlangıcından önce ya da süresi bittikten sonra görünmez.
        Assert.All(events, e =>
        {
            var parts = e.Split(',');
            Assert.True(string.CompareOrdinal(parts[1], "0:00:02.00") >= 0, e);
        });
        Assert.DoesNotContain("NaN", ass);
        Assert.DoesNotContain("{START}", ass);
    }

    [Fact]
    public void Slower_speed_makes_the_entrance_longer()
    {
        static int Events(TextSpeed speed)
        {
            var o = TextOverlay.Create(TextAnimation.BlurIn, 0);
            o.Speed = speed;
            o.Duration = 10;
            return TextAssBuilder.Build([o])!.Split('\n').Count(l => l.StartsWith("Dialogue:"));
        }
        Assert.True(Events(TextSpeed.VerySlow) > Events(TextSpeed.Normal));
        Assert.True(Events(TextSpeed.Normal) > Events(TextSpeed.VeryFast));
    }

    [Fact]
    public void Ease_out_curve_matches_css()
    {
        var ease = TextAssBuilder.Bezier(0.22, 1, 0.36, 1);
        Assert.Equal(0, ease(0));
        Assert.Equal(1, ease(1));
        Assert.True(ease(0.5) > 0.9); // yavaşlayarak durur: yarı zamanda yolun çoğu alınmış
    }

    [Fact]
    public void Document_round_trips_with_turkish_text()
    {
        var doc = new TextOverlayDocument { Items = [TextOverlay.Create(TextAnimation.Quote, 1)] };
        doc.Items[0].Text = "Ameller niyetlere göredir.";
        var back = TextOverlayDocument.FromJson(doc.ToJson());
        Assert.Equal("Ameller niyetlere göredir.", back.Items[0].Text);
        Assert.Equal(TextAnimation.Quote, back.Items[0].Animation);
        Assert.Contains("göredir", doc.ToJson());
    }

    /// <summary>Elle görsel kontrol için: HOOKCUT_TEXT_DUMP klasörüne her animasyonun ASS dosyasını yazar.</summary>
    [Fact]
    public void Dump_for_visual_check()
    {
        var dir = Environment.GetEnvironmentVariable("HOOKCUT_TEXT_DUMP");
        if (string.IsNullOrEmpty(dir)) return;
        Directory.CreateDirectory(dir);
        foreach (var info in TextAnimations.All)
            File.WriteAllText(Path.Combine(dir, info.Id + ".ass"), TextAssBuilder.Build([TextOverlay.Create(info.Id, 0)]));
    }
}

public class TransitionTests
{
    [Fact]
    public void No_transition_keeps_original_graph()
    {
        var plain = Kesitci.Core.Media.RenderComposer.Build(1400, 0, Kesitci.Core.Media.RenderLayers.None, null).Filter;
        var none = Kesitci.Core.Media.RenderComposer.Build(1400, 0, new Kesitci.Core.Media.RenderLayers(Transitions:
            new(Kesitci.Core.Media.TransitionEffect.None, Kesitci.Core.Media.TransitionEffect.None, 0.5, 1, 30)), null).Filter;
        Assert.Equal(plain, none);
        Assert.Null(Kesitci.Core.Media.Transitions.AudioFilter(null));
    }

    [Fact]
    public void Dip_fades_picture_and_sound_at_both_ends()
    {
        var spec = new Kesitci.Core.Media.TransitionSpec(Kesitci.Core.Media.TransitionEffect.Dip, Kesitci.Core.Media.TransitionEffect.Dip, 0.5, 1, 30);
        var filter = Kesitci.Core.Media.RenderComposer.Build(1400, 0, new Kesitci.Core.Media.RenderLayers(Transitions: spec), "altyazi.ass").Filter;
        Assert.Contains("fade=t=in:st=0:d=0.5:color=black", filter);
        Assert.Contains("fade=t=out:st=29:d=1:color=black", filter);
        // Altyazı efektten önce çizilir: kararınca o da kararır.
        Assert.True(filter.IndexOf("ass=altyazi.ass", StringComparison.Ordinal) < filter.IndexOf("fade=t=in", StringComparison.Ordinal));
        Assert.Equal("afade=t=in:st=0:d=0.5,afade=t=out:st=29:d=1", Kesitci.Core.Media.Transitions.AudioFilter(spec));
    }

    [Fact]
    public void Short_clip_shrinks_effects_so_they_do_not_overlap()
    {
        var (ti, to, s) = new Kesitci.Core.Media.TransitionSpec(Kesitci.Core.Media.TransitionEffect.Dip, Kesitci.Core.Media.TransitionEffect.Dip, 1.5, 1.5, 2).Times();
        Assert.True(ti + to <= 1.6 + 1e-9);
        Assert.True(s >= ti);
    }

    /// <summary>Elle kontrol için: HOOKCUT_TRANS_DUMP klasörüne her efektin filtresini ve ek girdilerini yazar.</summary>
    [Fact]
    public void Dump_for_visual_check()
    {
        var dir = Environment.GetEnvironmentVariable("HOOKCUT_TRANS_DUMP");
        if (string.IsNullOrEmpty(dir)) return;
        Directory.CreateDirectory(dir);
        foreach (var e in Enum.GetValues<Kesitci.Core.Media.TransitionEffect>().Skip(1))
        {
            var spec = new Kesitci.Core.Media.TransitionSpec(e, e, 1, 1, 6, Path.Combine(dir, "leak.png"));
            var g = Kesitci.Core.Media.RenderComposer.Build(1400, 400, new Kesitci.Core.Media.RenderLayers(Transitions: spec), null, 0.5);
            File.WriteAllText(Path.Combine(dir, e + ".txt"), g.Filter);
            File.WriteAllLines(Path.Combine(dir, e + ".inputs"), g.ExtraInputs);
        }
    }
}

public class RenderSmokeTests
{
    /// <summary>
    /// Elle çalıştırılan uçtan uca deneme: HOOKCUT_RENDER_INPUT (yatay kesit) ve HOOKCUT_RENDER_OUTPUT verilirse
    /// yazı + giriş/çıkış efektleriyle tam kalite dikey video üretir.
    /// </summary>
    [Fact]
    public async Task Full_render_with_texts_and_transitions()
    {
        var input = Environment.GetEnvironmentVariable("HOOKCUT_RENDER_INPUT");
        var output = Environment.GetEnvironmentVariable("HOOKCUT_RENDER_OUTPUT");
        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(output)) return;
        var log = new Kesitci.Core.Infrastructure.FileLog(Path.Combine(Path.GetTempPath(), "hookcut-test-logs"));
        var tools = new Kesitci.Core.Media.ToolLocator(log);
        var runner = new Kesitci.Core.Media.ProcessRunner(log);
        var info = await new Kesitci.Core.Media.MediaProbe(tools, runner).ProbeAsync(input, CancellationToken.None);
        var texts = TextAssBuilder.Build([TextOverlay.Create(TextAnimation.LowerThird, 1), TextOverlay.Create(TextAnimation.Marker, 5)]);
        var spec = new Kesitci.Core.Media.TransitionSpec(Kesitci.Core.Media.TransitionEffect.Bars, Kesitci.Core.Media.TransitionEffect.Mono,
            1, 1.5, info.Duration.TotalSeconds);
        var request = new Kesitci.Core.Media.RenderRequest(input, output, info, 1400, 300, null,
            new Kesitci.Core.Media.RenderLayers(Transitions: spec), texts);
        await new Kesitci.Core.Media.VerticalRenderService(tools, runner, log)
            .RenderAsync(request, new Progress<Kesitci.Core.Infrastructure.TaskProgress>(), CancellationToken.None);
        Assert.True(File.Exists(output));
    }
}
