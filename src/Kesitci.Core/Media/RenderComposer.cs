using System.Globalization;
using System.Text;
using Kesitci.Core.Subtitles;

namespace Kesitci.Core.Media;

/// <summary>Videonun neresine konacağı. Alt konumlar Shorts düğmelerinin üstünde kalır.</summary>
public enum OverlayPosition { TopLeft, TopCenter, TopRight, Center, BottomLeft, BottomCenter, BottomRight }

/// <summary>Durağan resim katmanı (logo ya da çerçeve). WidthPercent: 1080'in yüzdesi; 100 = tam genişlik.</summary>
public sealed record ImageOverlay(string Path, OverlayPosition Position, int WidthPercent, int OpacityPercent = 100);

/// <summary>PNG kare dizisinden animasyon (ör. abone ol). Start: videonun kaçıncı saniyesinde başlayacağı.</summary>
public sealed record AnimationOverlay(string FramePattern, int FrameRate, double Start, OverlayPosition Position, int WidthPercent);

/// <param name="Transitions">Videonun giriş/çıkış efekti; null ise yok.</param>
public sealed record RenderLayers(ImageOverlay? Frame = null, ImageOverlay? Logo = null, IReadOnlyList<AnimationOverlay>? Animations = null,
    TransitionSpec? Transitions = null)
{
    public static readonly RenderLayers None = new();
    public bool IsEmpty => Frame is null && Logo is null && (Animations is null || Animations.Count == 0) && Transitions is not { HasAny: true };
}

/// <summary>
/// Dikey videonun ffmpeg filtre grafiğini kurar: bulanık arka plan + kadraj, üstüne sırasıyla çerçeve, logo,
/// animasyonlar ve en üstte altyazı. Önizleme karesi, oynatma önizlemesi ve asıl video aynı grafiği kullanır.
/// </summary>
public static class RenderComposer
{
    public const string OutputLabel = "[vout]";

    /// <summary>Kenarlardan boşluk ve Shorts arayüzünün altta kapladığı alan (1920 yüksekliğe göre).</summary>
    public const int EdgeMargin = 50, TopMargin = 90, BottomSafe = 420;

    public sealed record Graph(string Filter, IReadOnlyList<string> ExtraInputs);

    /// <summary>Önizlemelerin çizildiği ölçek: 540x960. Son video her zaman 1 (1080x1920).</summary>
    public const double PreviewScale = 0.5;

    /// <param name="scale">
    /// Tüm grafiğin ölçeği. Önizlemede (0.5) bütün iş baştan küçük boyutta yapılır; görüntü aynı, yalnızca çözünürlük düşük.
    /// Altyazı ölçeklenmez: ASS PlayRes 1080x1920 olduğu için libass kendisi ölçekler.
    /// </param>
    /// <param name="textAssFile">Yazı katmanının ASS dosyası (altyazının altında çizilir); null ise yok.</param>
    public static Graph Build(int foregroundHeight, int cropX, RenderLayers layers, string? assFile, double scale = 1,
        string? textAssFile = null)
    {
        int S(double value) => (int)Math.Round(value * scale);
        int Even(double value) => (int)Math.Round(value * scale / 2) * 2;
        var w = Even(CropMath.OutputWidth);
        var h = Even(CropMath.OutputHeight);
        var fgH = Even(foregroundHeight);
        var sb = new StringBuilder();
        var inputs = new List<string>();

        sb.Append("[0:v]split[a][b];");
        sb.Append($"[a]scale={w}:{h}:force_original_aspect_ratio=increase,crop={w}:{h},boxblur={Math.Max(1, S(25))}:2[bg];");
        sb.Append($"[b]scale=-2:{fgH},crop={w}:{fgH}:{S(cropX)}:0[fg];");
        sb.Append("[bg][fg]overlay=0:(H-h)/2[v0]");

        var current = "v0";
        var step = 0;
        var inputIndex = 1;

        void AddImage(ImageOverlay overlay, bool fullFrame)
        {
            inputs.AddRange(["-i", overlay.Path]);
            var layer = $"l{step}";
            var resize = fullFrame ? $"scale={w}:{h}" : $"scale={Width(overlay.WidthPercent, scale)}:-1";
            var alpha = overlay.OpacityPercent < 100
                ? $",colorchannelmixer=aa={(overlay.OpacityPercent / 100.0).ToString("0.##", CultureInfo.InvariantCulture)}"
                : "";
            sb.Append($";[{inputIndex}:v]{resize},format=rgba{alpha}[{layer}]");
            var (x, y) = fullFrame ? ("0", "0") : Place(overlay.Position, scale);
            var next = $"v{++step}";
            sb.Append($";[{current}][{layer}]overlay={x}:{y}[{next}]");
            current = next;
            inputIndex++;
        }

        if (layers.Frame is { } frame) AddImage(frame, fullFrame: true);
        if (layers.Logo is { } logo) AddImage(logo, fullFrame: false);

        foreach (var animation in layers.Animations ?? [])
        {
            inputs.AddRange(["-framerate", animation.FrameRate.ToString(CultureInfo.InvariantCulture), "-i", animation.FramePattern]);
            var layer = $"l{step}";
            var start = animation.Start.ToString("0.###", CultureInfo.InvariantCulture);
            // Kare dizisi 0'dan başlar; videonun istenen saniyesine kaydırılır, bitince kaybolur (eof_action=pass).
            sb.Append($";[{inputIndex}:v]scale={Width(animation.WidthPercent, scale)}:-1,format=rgba,setpts=PTS+{start}/TB[{layer}]");
            var (x, y) = Place(animation.Position, scale);
            var next = $"v{++step}";
            sb.Append($";[{current}][{layer}]overlay={x}:{y}:eof_action=pass[{next}]");
            current = next;
            inputIndex++;
        }

        var tail = new List<string>();
        if (textAssFile is not null) tail.Add($"ass={textAssFile}:fontsdir={FontStore.DirName}");
        if (assFile is not null) tail.Add($"ass={assFile}:fontsdir={FontStore.DirName}");

        // Giriş/çıkış efekti her şey çizildikten sonra: altyazı ve yazılar da kararır, bulanıklaşır.
        if (layers.Transitions is { HasAny: true } transitions)
        {
            if (tail.Count > 0)
            {
                sb.Append($";[{current}]{string.Join(',', tail)}[vt]");
                current = "vt";
                tail.Clear();
            }
            Transitions.AppendVideo(sb, inputs, ref current, ref inputIndex, transitions, w, h, scale);
        }

        tail.Add("format=yuv420p");
        sb.Append($";[{current}]{string.Join(',', tail)}{OutputLabel}");

        return new Graph(sb.ToString(), inputs);
    }

    private static int Width(int percent, double scale = 1) =>
        (int)Math.Round(Math.Clamp(percent, 5, 100) * CropMath.OutputWidth / 100 / 2 * 2 * scale / 2) * 2;

    /// <summary>ffmpeg overlay ifadeleri: W/H ana görüntü, w/h katman boyutu.</summary>
    public static (string X, string Y) Place(OverlayPosition position, double scale = 1)
    {
        string N(int value) => ((int)Math.Round(value * scale)).ToString(CultureInfo.InvariantCulture);
        var left = N(EdgeMargin);
        var right = $"W-w-{N(EdgeMargin)}";
        const string centerX = "(W-w)/2";
        var top = N(TopMargin);
        var bottom = $"H-h-{N(BottomSafe)}";
        return position switch
        {
            OverlayPosition.TopLeft => (left, top),
            OverlayPosition.TopCenter => (centerX, top),
            OverlayPosition.TopRight => (right, top),
            OverlayPosition.Center => (centerX, "(H-h)/2"),
            OverlayPosition.BottomLeft => (left, bottom),
            OverlayPosition.BottomCenter => (centerX, bottom),
            OverlayPosition.BottomRight => (right, bottom),
            _ => (right, top),
        };
    }
}
