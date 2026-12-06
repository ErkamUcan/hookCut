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

public sealed record RenderLayers(ImageOverlay? Frame = null, ImageOverlay? Logo = null, IReadOnlyList<AnimationOverlay>? Animations = null)
{
    public static readonly RenderLayers None = new();
    public bool IsEmpty => Frame is null && Logo is null && (Animations is null || Animations.Count == 0);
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

    /// <param name="scaleTo">Önizleme oynatması için küçültülmüş çıktı (ör. 540x960); null ise 1080x1920.</param>
    public static Graph Build(int foregroundHeight, int cropX, RenderLayers layers, string? assFile, (int W, int H)? scaleTo = null)
    {
        var w = CropMath.OutputWidth;
        var h = CropMath.OutputHeight;
        var sb = new StringBuilder();
        var inputs = new List<string>();

        sb.Append("[0:v]split[a][b];");
        sb.Append($"[a]scale={w}:{h}:force_original_aspect_ratio=increase,crop={w}:{h},boxblur=25:2[bg];");
        sb.Append($"[b]scale=-2:{foregroundHeight},crop={w}:{foregroundHeight}:{cropX}:0[fg];");
        sb.Append("[bg][fg]overlay=0:(H-h)/2[v0]");

        var current = "v0";
        var step = 0;
        var inputIndex = 1;

        void AddImage(ImageOverlay overlay, bool fullFrame)
        {
            inputs.AddRange(["-i", overlay.Path]);
            var layer = $"l{step}";
            var scale = fullFrame ? $"scale={w}:{h}" : $"scale={Width(overlay.WidthPercent)}:-1";
            var alpha = overlay.OpacityPercent < 100
                ? $",colorchannelmixer=aa={(overlay.OpacityPercent / 100.0).ToString("0.##", CultureInfo.InvariantCulture)}"
                : "";
            sb.Append($";[{inputIndex}:v]{scale},format=rgba{alpha}[{layer}]");
            var (x, y) = fullFrame ? ("0", "0") : Place(overlay.Position);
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
            sb.Append($";[{inputIndex}:v]scale={Width(animation.WidthPercent)}:-1,format=rgba,setpts=PTS+{start}/TB[{layer}]");
            var (x, y) = Place(animation.Position);
            var next = $"v{++step}";
            sb.Append($";[{current}][{layer}]overlay={x}:{y}:eof_action=pass[{next}]");
            current = next;
            inputIndex++;
        }

        var tail = new List<string>();
        if (assFile is not null) tail.Add($"ass={assFile}:fontsdir={FontStore.DirName}");
        if (scaleTo is { } size) tail.Add($"scale={size.W}:{size.H}");
        tail.Add("format=yuv420p");
        sb.Append($";[{current}]{string.Join(',', tail)}{OutputLabel}");

        return new Graph(sb.ToString(), inputs);
    }

    private static int Width(int percent) => Math.Clamp(percent, 5, 100) * CropMath.OutputWidth / 100 / 2 * 2;

    /// <summary>ffmpeg overlay ifadeleri: W/H ana görüntü, w/h katman boyutu.</summary>
    public static (string X, string Y) Place(OverlayPosition position)
    {
        var left = EdgeMargin.ToString(CultureInfo.InvariantCulture);
        var right = $"W-w-{EdgeMargin}";
        const string centerX = "(W-w)/2";
        var top = TopMargin.ToString(CultureInfo.InvariantCulture);
        var bottom = $"H-h-{BottomSafe}";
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
