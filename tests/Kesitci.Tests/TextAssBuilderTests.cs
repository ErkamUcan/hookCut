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
