using System.Globalization;
using System.Text;

namespace Kesitci.Core.Media;

public enum TransitionEffect { None, Dip, Blur, Push, Flash, Bars, LightLeak, Mono }

/// <summary>Kanal şablonu: videonun giriş ve çıkış efekti (ayarlarda saklanır).</summary>
public sealed class TransitionSettings
{
    public static readonly double[] Durations = [0.5, 1, 1.5];

    public TransitionEffect In { get; set; } = TransitionEffect.None;
    public TransitionEffect Out { get; set; } = TransitionEffect.None;
    public double InSeconds { get; set; } = 0.5;
    public double OutSeconds { get; set; } = 1;

    public TransitionSettings Clone() => (TransitionSettings)MemberwiseClone();
}

/// <summary>Render için: efektler, süreleri, kesitin süresi ve ışık sızması resmi.</summary>
public sealed record TransitionSpec(TransitionEffect In, TransitionEffect Out, double InSeconds, double OutSeconds, double ClipSeconds,
    string? LeakImage = null)
{
    public bool HasAny => In != TransitionEffect.None || Out != TransitionEffect.None;
    public bool NeedsLeak => In == TransitionEffect.LightLeak || Out == TransitionEffect.LightLeak;

    /// <summary>Kısa videoda giriş ve çıkış çakışmasın: ikisi birlikte videonun en fazla %80'i.</summary>
    public (double In, double Out, double OutStart) Times()
    {
        var ti = In == TransitionEffect.None ? 0 : InSeconds;
        var to = Out == TransitionEffect.None ? 0 : OutSeconds;
        var limit = Math.Max(0.2, ClipSeconds * 0.8);
        if (ti + to > limit)
        {
            var k = limit / (ti + to);
            ti *= k;
            to *= k;
        }
        return (ti, to, Math.Max(0, ClipSeconds - to));
    }
}

public sealed record TransitionInfo(TransitionEffect Id, string Name, string Description, string Tip);

public static class Transitions
{
    public static IReadOnlyList<TransitionInfo> All { get; } =
    [
        new(TransitionEffect.None, Strings.TransNone, Strings.TransNoneDesc, Strings.TransNoneTip),
        new(TransitionEffect.Dip, Strings.TransDip, Strings.TransDipDesc, Strings.TransDipTip),
        new(TransitionEffect.Blur, Strings.TransBlur, Strings.TransBlurDesc, Strings.TransBlurTip),
        new(TransitionEffect.Push, Strings.TransPush, Strings.TransPushDesc, Strings.TransPushTip),
        new(TransitionEffect.Flash, Strings.TransFlash, Strings.TransFlashDesc, Strings.TransFlashTip),
        new(TransitionEffect.Bars, Strings.TransBars, Strings.TransBarsDesc, Strings.TransBarsTip),
        new(TransitionEffect.LightLeak, Strings.TransLeak, Strings.TransLeakDesc, Strings.TransLeakTip),
        new(TransitionEffect.Mono, Strings.TransMono, Strings.TransMonoDesc, Strings.TransMonoTip),
    ];

    public static TransitionInfo Get(TransitionEffect id) => All.FirstOrDefault(t => t.Id == id) ?? All[0];

    private static string N(double v) => Math.Round(v, 3).ToString("0.###", CultureInfo.InvariantCulture);

    // ffmpeg ifadelerinde yumuşak eğriler: x 0..1.
    private static string EaseOut(string x) => $"(1-pow(1-({x}),3))";
    private static string EaseInOut(string x) => $"(({x})*({x})*(3-2*({x})))";
    private static string EaseIn(string x) => $"pow({x},3)";
    private static string Progress(double start, double duration) => $"clip((t-{N(start)})/{N(Math.Max(0.01, duration))},0,1)";

    /// <summary>
    /// Giriş/çıkış filtrelerini grafiğe ekler. Bütün katmanlar (altyazı, logo, yazı) çizildikten sonra uygulanır; video
    /// gerçekten kararıyormuş gibi görünür. Zaman ifadeleri karenin kendi zamanına (t) göredir; önizleme -copyts ile
    /// aynı zamanları görür.
    /// </summary>
    public static void AppendVideo(StringBuilder sb, List<string> inputs, ref string current, ref int inputIndex, TransitionSpec spec,
        int w, int h, double scale)
    {
        var cur = current;
        var idx = inputIndex;
        var (ti, to, s) = spec.Times();
        var step = 0;
        string Next() => $"tr{step++}";

        void Chain(string filters)
        {
            var next = Next();
            sb.Append($";[{cur}]{filters}[{next}]");
            cur = next;
        }

        void Fade(bool fadeIn, double start, double duration, string color = "black") =>
            Chain($"fade=t={(fadeIn ? "in" : "out")}:st={N(start)}:d={N(Math.Max(0.01, duration))}:color={color}");

        // Bir efekt varyantını (bulanık) zamanla saydamlaşan katman olarak üste bindirir; yalnızca kendi penceresinde çalışır.
        void BlurOverlay(bool fadeIn, double start, double duration)
        {
            var window = fadeIn ? $"lt(t,{N(start + duration)})" : $"gte(t,{N(start)})";
            var a = Next();
            var b = Next();
            var blurred = Next();
            var sigma = N(36 * scale);
            var alphaFade = fadeIn
                ? $"fade=t=out:st={N(start)}:d={N(duration)}:alpha=1"
                : $"fade=t=in:st={N(start)}:d={N(duration)}:alpha=1";
            sb.Append($";[{cur}]split[{a}][{b}]");
            sb.Append($";[{b}]gblur=sigma={sigma}:enable='{window}',format=yuva420p,{alphaFade}[{blurred}]");
            var next = Next();
            sb.Append($";[{a}][{blurred}]overlay=enable='{window}'[{next}]");
            cur = next;
        }

        void Leak(double start, double duration)
        {
            if (spec.LeakImage is null) return;
            var size = (int)(Math.Round(w * 1.6 / 2) * 2);
            inputs.AddRange(["-loop", "1", "-framerate", "30", "-t", N(spec.ClipSeconds + 1), "-i", spec.LeakImage]);
            var leak = Next();
            var peak = start + duration * 0.35;
            sb.Append($";[{idx}:v]scale={size}:{size},format=rgba," +
                      $"fade=t=in:st={N(start)}:d={N(peak - start)}:alpha=1," +
                      $"fade=t=out:st={N(peak)}:d={N(start + duration - peak)}:alpha=1[{leak}]");
            idx++;
            // Işık sol üstten sağ alta doğru süzülür (ortası: -0,2W → 0,8W; 0,1H → 0,7H).
            var p = EaseInOut(Progress(start, duration));
            var x = $"{N(-0.2 * w - size / 2.0)}+{N(1.0 * w)}*{p}";
            var y = $"{N(0.1 * h - size / 2.0)}+{N(0.6 * h)}*{p}";
            var window = $"between(t,{N(start)},{N(start + duration)})";
            var next = Next();
            sb.Append($";[{cur}][{leak}]overlay=x='{x}':y='{y}':enable='{window}'[{next}]");
            cur = next;
        }

        // Üst ve alt siyah bant: yarım ekran boyunda siyah katmanlar yukarıdan/aşağıdan kayar (yükseklik = görüntünün oranı).
        // drawbox zamana bağlı boyutu her karede hesaplamadığı için overlay'in konum ifadesi kullanılır.
        void Bars(string window, string heightRatio)
        {
            var half = h / 2;
            var top = Next();
            var bottom = Next();
            sb.Append($";color=c=black:s={w}x{half}:r=30:d={N(spec.ClipSeconds + 1)},split[{top}][{bottom}]");
            var mid = Next();
            sb.Append($";[{cur}][{top}]overlay=x=0:y='{h}*({heightRatio})-{half}':enable='{window}'[{mid}]");
            var next = Next();
            sb.Append($";[{mid}][{bottom}]overlay=x=0:y='{h}-{h}*({heightRatio})':enable='{window}'[{next}]");
            cur = next;
        }

        // Yakınlaşma: giriş ve çıkış tek ölçek ifadesinde; sonra ortadan kırpılır.
        var zoomTerms = new List<string>();
        if (spec.In == TransitionEffect.Push) zoomTerms.Add($"0.12*(1-{EaseOut(Progress(0, ti))})");
        if (spec.Out == TransitionEffect.Push) zoomTerms.Add($"0.06*{EaseInOut(Progress(s, to))}");
        if (zoomTerms.Count > 0)
            Chain($"scale=w='trunc({w}*(1+{string.Join('+', zoomTerms)})/2)*2':h=-2:eval=frame,crop={w}:{h}");

        // Renk doygunluğu: siyah-beyazdan renge / renkten siyah-beyaza.
        var monoTerms = new List<string>();
        if (spec.In == TransitionEffect.Mono) monoTerms.Add(EaseInOut(Progress(0, ti)));
        if (spec.Out == TransitionEffect.Mono) monoTerms.Add($"(1-{EaseInOut(Progress(s, to * 0.75))})");
        if (monoTerms.Count > 0) Chain($"hue=s='{string.Join('*', monoTerms)}'");

        switch (spec.In)
        {
            case TransitionEffect.Blur:
                BlurOverlay(fadeIn: true, 0, ti);
                Fade(true, 0, ti * 0.5);
                break;
            case TransitionEffect.Push:
                Fade(true, 0, ti * 0.45);
                break;
            case TransitionEffect.Flash:
                Fade(true, 0, ti, "white");
                break;
            case TransitionEffect.Bars:
            {
                // Perde: yarıdan bant (%13) boyuna hızla açılır, kısa durur, sonra çekilir.
                var p = Progress(0, ti);
                var height = $"if(lt({p},0.45),0.5-0.37*{EaseOut($"{p}/0.45")},if(lt({p},0.7),0.13,0.13*(1-{EaseInOut($"({p}-0.7)/0.3")})))";
                Bars($"lt(t,{N(ti * 0.98)})", height);
                break;
            }
            case TransitionEffect.LightLeak:
                Leak(0, ti);
                Fade(true, 0, ti * 0.6);
                break;
            case TransitionEffect.Mono:
                Fade(true, 0, ti * 0.3);
                break;
            case TransitionEffect.Dip:
                Fade(true, 0, ti);
                break;
        }

        switch (spec.Out)
        {
            case TransitionEffect.Blur:
                BlurOverlay(fadeIn: false, s, to);
                Fade(false, s + to * 0.5, to * 0.5);
                break;
            case TransitionEffect.Push:
                Fade(false, s + to * 0.4, to * 0.6);
                break;
            case TransitionEffect.Flash:
                Fade(false, s, to, "white");
                break;
            case TransitionEffect.Bars:
            {
                var p = Progress(s, to);
                var height = $"if(lt({p},0.4),0.13*{EaseOut($"{p}/0.4")},0.13+0.37*{EaseIn($"({p}-0.4)/0.6")})";
                Bars($"gte(t,{N(s + to * 0.02)})", height);
                break;
            }
            case TransitionEffect.LightLeak:
                Leak(s, to);
                Fade(false, s + to * 0.45, to * 0.55);
                break;
            case TransitionEffect.Mono:
                Fade(false, s + to * 0.6, to * 0.4);
                break;
            case TransitionEffect.Dip:
                Fade(false, s, to);
                break;
        }
            current = cur;
        inputIndex = idx;
    }

    /// <summary>Ses de görüntüyle birlikte yumuşakça açılıp kapanır. Efekt yoksa null.</summary>
    public static string? AudioFilter(TransitionSpec? spec)
    {
        if (spec is not { HasAny: true }) return null;
        var (ti, to, s) = spec.Times();
        var parts = new List<string>();
        if (spec.In != TransitionEffect.None) parts.Add($"afade=t=in:st=0:d={N(ti)}");
        if (spec.Out != TransitionEffect.None) parts.Add($"afade=t=out:st={N(s)}:d={N(to)}");
        return string.Join(',', parts);
    }
}
