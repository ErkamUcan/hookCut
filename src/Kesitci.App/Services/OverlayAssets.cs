using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;

namespace Kesitci.App.Services;

public sealed record AssetChoice(string Key, string Name);

/// <summary>
/// Uygulamanın kendi çizdiği çerçeveler (1080x1920, ortası şeffaf PNG) ve abone ol animasyonları (şeffaf PNG kare dizisi).
/// Dışarıdan dosya indirilmez; ilk kullanımda üretilip %LOCALAPPDATA%\Kesitci\assets altında saklanır.
/// </summary>
public static class OverlayAssets
{
    /// <summary>Çizim değişince eski önbellek kullanılmasın diye klasör adına eklenir.</summary>
    private const int Version = 1;

    public const int FrameRate = 30;
    public const double SubscribeSeconds = 3.0;
    private const int AnimWidth = 700, AnimHeight = 240;

    public const string CustomFrameKey = "ozel";

    public static readonly IReadOnlyList<AssetChoice> Frames =
    [
        new("ince-beyaz", Strings.FrameThinWhite),
        new("altin", Strings.FrameGold),
        new("yuvarlak", Strings.FrameRounded),
        new("sinema", Strings.FrameCinema),
        new("geometrik", Strings.FrameGeometric),
        new("kose-susu", Strings.FrameCorners),
        new("golge", Strings.FrameVignette),
        new("neon", Strings.FrameNeon),
    ];

    public static readonly IReadOnlyList<AssetChoice> SubscribeStyles =
    [
        new("buton", Strings.SubscribeStyleButton),
        new("zil", Strings.SubscribeStyleBell),
        new("sade", Strings.SubscribeStylePlain),
        new("rozet", Strings.SubscribeStyleBadge),
    ];

    private static string Root => Path.Combine(AppPaths.LocalRoot, "assets", "v" + Version);

    // ---- Çerçeveler ----

    /// <summary>Giriş/çıkıştaki "ışık sızması": ortası sıcak turuncu, kenarlara doğru saydamlaşan yuvarlak ışık.</summary>
    public static string LightLeakPath()
    {
        var path = Path.Combine(Root, "light-leak.png");
        if (File.Exists(path)) return path;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Save(Render(800, 800, dc =>
        {
            var brush = new RadialGradientBrush
            {
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(242, 255, 170, 80), 0),
                    new GradientStop(Color.FromArgb(140, 255, 110, 40), 0.45),
                    new GradientStop(Color.FromArgb(0, 255, 90, 30), 1),
                },
            };
            dc.DrawEllipse(brush, null, new Point(400, 400), 400, 400);
        }), path);
        return path;
    }

    public static string FramePath(string key)
    {
        var path = Path.Combine(Root, "frames", key + ".png");
        if (File.Exists(path)) return path;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Save(Render(1080, 1920, dc => DrawFrame(dc, key)), path);
        return path;
    }

    private static readonly Color Gold = Color.FromRgb(0xD4, 0xAF, 0x37);

    private static void DrawFrame(DrawingContext dc, string key)
    {
        const double w = 1080, h = 1920;
        switch (key)
        {
            case "altin":
                dc.DrawRectangle(null, new Pen(new SolidColorBrush(Gold), 9), new Rect(24, 24, w - 48, h - 48));
                dc.DrawRectangle(null, new Pen(new SolidColorBrush(Gold), 3), new Rect(46, 46, w - 92, h - 92));
                break;

            case "yuvarlak":
            {
                var outside = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(0, 0, w, h)),
                    new RectangleGeometry(new Rect(0, 0, w, h), 80, 80));
                dc.DrawGeometry(Brushes.Black, null, outside);
                break;
            }

            case "sinema":
                dc.DrawRectangle(Brushes.Black, null, new Rect(0, 0, w, 170));
                dc.DrawRectangle(Brushes.Black, null, new Rect(0, h - 170, w, 170));
                break;

            case "geometrik":
            {
                var band = new SolidColorBrush(Color.FromArgb(200, 12, 20, 32));
                var pen = new Pen(new SolidColorBrush(Gold), 3);
                foreach (var top in new[] { 0.0, h - 120 })
                {
                    dc.DrawRectangle(band, null, new Rect(0, top, w, 120));
                    dc.DrawLine(pen, new Point(0, top == 0 ? 118 : top + 2), new Point(w, top == 0 ? 118 : top + 2));
                    for (var x = 45.0; x < w; x += 90) dc.DrawGeometry(null, pen, EightPointStar(new Point(x, top + 60), 30));
                }
                break;
            }

            case "kose-susu":
            {
                var pen = new Pen(new SolidColorBrush(Gold), 8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                const double m = 40, len = 170;
                foreach (var (cx, cy, dx, dy) in new[] { (m, m, 1, 1), (w - m, m, -1, 1), (m, h - m, 1, -1), (w - m, h - m, -1, -1) })
                {
                    dc.DrawLine(pen, new Point(cx, cy), new Point(cx + dx * len, cy));
                    dc.DrawLine(pen, new Point(cx, cy), new Point(cx, cy + dy * len));
                    dc.DrawGeometry(new SolidColorBrush(Gold), null, Diamond(new Point(cx + dx * 34, cy + dy * 34), 14));
                }
                break;
            }

            case "golge":
            {
                var brush = new RadialGradientBrush
                {
                    RadiusX = 0.75, RadiusY = 0.62,
                    GradientStops =
                    {
                        new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.62),
                        new GradientStop(Color.FromArgb(190, 0, 0, 0), 1.0),
                    },
                };
                dc.DrawRectangle(brush, null, new Rect(0, 0, w, h));
                break;
            }

            case "neon":
            {
                var rect = new Rect(30, 30, w - 60, h - 60);
                foreach (var (width, alpha) in new[] { (34.0, 30), (22.0, 60), (12.0, 140), (5.0, 255) })
                {
                    var color = alpha == 255 ? Color.FromRgb(0xE8, 0xFF, 0xFF) : Color.FromArgb((byte)alpha, 0x00, 0xE5, 0xFF);
                    dc.DrawRoundedRectangle(null, new Pen(new SolidColorBrush(color), width), rect, 50, 50);
                }
                break;
            }

            default: // ince-beyaz
                dc.DrawRoundedRectangle(null, new Pen(Brushes.White, 6), new Rect(28, 28, w - 56, h - 56), 40, 40);
                break;
        }
    }

    private static Geometry EightPointStar(Point c, double r)
    {
        var g = new StreamGeometry();
        using (var ctx = g.Open())
        {
            for (var i = 0; i < 16; i++)
            {
                var radius = i % 2 == 0 ? r : r * 0.55;
                var angle = Math.PI / 8 * i - Math.PI / 2;
                var p = new Point(c.X + radius * Math.Cos(angle), c.Y + radius * Math.Sin(angle));
                if (i == 0) ctx.BeginFigure(p, false, true);
                else ctx.LineTo(p, true, false);
            }
        }
        g.Freeze();
        return g;
    }

    private static Geometry Diamond(Point c, double r) =>
        Polygon(new Point(c.X, c.Y - r), new Point(c.X + r, c.Y), new Point(c.X, c.Y + r), new Point(c.X - r, c.Y));

    private static Geometry Polygon(params Point[] points)
    {
        var g = new StreamGeometry();
        using (var ctx = g.Open())
        {
            ctx.BeginFigure(points[0], true, true);
            for (var i = 1; i < points.Length; i++) ctx.LineTo(points[i], true, false);
        }
        g.Freeze();
        return g;
    }

    // ---- Abone ol animasyonları ----

    /// <summary>Kare dizisinin ffmpeg deseni (…\%03d.png). Yoksa üretir.</summary>
    public static string SubscribePattern(string style)
    {
        var dir = SubscribeDir(style);
        var frameCount = (int)(SubscribeSeconds * FrameRate);
        if (!File.Exists(Path.Combine(dir, frameCount.ToString("000", CultureInfo.InvariantCulture) + ".png")))
        {
            Directory.CreateDirectory(dir);
            for (var i = 1; i <= frameCount; i++)
            {
                var t = (i - 1) / (double)FrameRate;
                Save(Render(AnimWidth, AnimHeight, dc => DrawSubscribe(dc, style, t)),
                    Path.Combine(dir, i.ToString("000", CultureInfo.InvariantCulture) + ".png"));
            }
        }
        return Path.Combine(dir, "%03d.png");
    }

    /// <summary>Listede göstermek için animasyonun en belirgin anı.</summary>
    public static string SubscribeThumbnail(string style)
    {
        SubscribePattern(style);
        return Path.Combine(SubscribeDir(style), "040.png");
    }

    /// <summary>Animasyonda yazı olduğu için her arayüz dilinin kendi önbelleği var.</summary>
    private static string SubscribeDir(string style) =>
        Path.Combine(Root, "subscribe", Strings.Language == UiLanguage.English ? "en" : "tr", style);

    private static readonly Color Red = Color.FromRgb(0xE5, 0x1E, 0x1E);
    private static readonly Typeface Bold = new(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Black, FontStretches.Normal);

    private static void DrawSubscribe(DrawingContext dc, string style, double t)
    {
        var center = new Point(AnimWidth / 2.0, AnimHeight / 2.0);
        // Giriş (0–0,35 sn) ve çıkış (son 0,4 sn) için ortak saydamlık.
        var fade = Math.Clamp(Math.Min(t / 0.25, (SubscribeSeconds - t) / 0.4), 0, 1);
        dc.PushOpacity(fade);

        switch (style)
        {
            case "sade":
            {
                var rise = (1 - EaseOut(Math.Clamp(t / 0.4, 0, 1))) * 30;
                DrawText(dc, Strings.AnimDontForget, 52, Brushes.White, new Point(center.X, center.Y - 10 + rise), shadow: true);
                var line = EaseOut(Math.Clamp((t - 0.4) / 0.5, 0, 1));
                dc.DrawRoundedRectangle(new SolidColorBrush(Red), null,
                    new Rect(center.X - 220 * line, center.Y + 40 + rise, 440 * line, 9), 4, 4);
                break;
            }

            case "rozet":
            {
                var pop = EaseOutBack(Math.Clamp(t / 0.35, 0, 1));
                var pulse = 1 + 0.06 * Math.Sin(Math.Max(0, t - 0.4) * Math.PI * 2 * 1.3);
                dc.PushTransform(new ScaleTransform(pop * pulse, pop * pulse, center.X, center.Y));
                dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(90, 0, 0, 0)), null, new Point(center.X + 4, center.Y + 6), 108, 108);
                dc.DrawEllipse(new SolidColorBrush(Red), new Pen(Brushes.White, 6), center, 104, 104);
                DrawText(dc, Strings.AnimBadgeLine1, 40, Brushes.White, new Point(center.X, center.Y - 20));
                DrawText(dc, Strings.AnimBadgeLine2, 40, Brushes.White, new Point(center.X, center.Y + 24));
                dc.Pop();
                break;
            }

            default: // "buton" ve "zil"
            {
                var withBell = style == "zil";
                var clicked = !withBell && t >= 1.35;
                var pop = EaseOutBack(Math.Clamp(t / 0.35, 0, 1));
                var press = !withBell && t is >= 1.25 and < 1.4 ? 0.92 : 1.0;
                var size = new Size(withBell ? 470 : 430, 116);
                var rect = new Rect(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height);

                dc.PushTransform(new ScaleTransform(pop * press, pop * press, center.X, center.Y));
                dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(90, 0, 0, 0)), null,
                    new Rect(rect.X + 4, rect.Y + 7, rect.Width, rect.Height), 58, 58);
                dc.DrawRoundedRectangle(new SolidColorBrush(clicked ? Color.FromRgb(0x5A, 0x5A, 0x5A) : Red), null, rect, 58, 58);

                if (withBell)
                {
                    var swing = t > 0.9 ? 18 * Math.Sin((t - 0.9) * Math.PI * 6) * Math.Max(0, 1 - (t - 0.9) / 1.2) : 0;
                    var bellCenter = new Point(rect.X + 70, center.Y);
                    dc.PushTransform(new RotateTransform(swing, bellCenter.X, bellCenter.Y - 30));
                    DrawBell(dc, bellCenter);
                    dc.Pop();
                    DrawText(dc, Strings.AnimSubscribe, 46, Brushes.White, new Point(center.X + 34, center.Y));
                }
                else
                {
                    DrawText(dc, clicked ? Strings.AnimSubscribed : Strings.AnimSubscribe, clicked ? 40 : 46, Brushes.White, center);
                }
                dc.Pop();

                if (!withBell)
                {
                    // El imleci sağ alttan gelir, butona tıklar, biraz bekleyip çekilir.
                    var target = new Point(center.X + 60, center.Y + 20);
                    var start = new Point(AnimWidth - 20, AnimHeight + 40);
                    var move = EaseInOut(Math.Clamp((t - 0.55) / 0.65, 0, 1));
                    var leave = EaseInOut(Math.Clamp((t - 2.0) / 0.5, 0, 1));
                    var p = new Point(start.X + (target.X - start.X) * move + (start.X - target.X) * leave,
                                      start.Y + (target.Y - start.Y) * move + (start.Y - target.Y) * leave);
                    var cursorScale = t is >= 1.25 and < 1.4 ? 0.85 : 1.0;
                    DrawCursor(dc, p, 1.5 * cursorScale);
                }
                break;
            }
        }

        dc.Pop();
    }

    private static void DrawText(DrawingContext dc, string text, double size, Brush brush, Point center, bool shadow = false)
    {
        var ft = new FormattedText(text, CultureInfo.GetCultureInfo("tr-TR"), FlowDirection.LeftToRight, Bold, size, brush, 1.0);
        var origin = new Point(center.X - ft.Width / 2, center.Y - ft.Height / 2);
        if (shadow)
        {
            var sh = new FormattedText(text, CultureInfo.GetCultureInfo("tr-TR"), FlowDirection.LeftToRight, Bold, size,
                new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)), 1.0);
            dc.DrawText(sh, new Point(origin.X + 3, origin.Y + 4));
        }
        dc.DrawText(ft, origin);
    }

    private static void DrawBell(DrawingContext dc, Point c)
    {
        var body = Geometry.Parse(
            $"M {Num(c.X - 26)},{Num(c.Y + 18)} C {Num(c.X - 26)},{Num(c.Y - 30)} {Num(c.X - 18)},{Num(c.Y - 38)} {Num(c.X)},{Num(c.Y - 38)} " +
            $"C {Num(c.X + 18)},{Num(c.Y - 38)} {Num(c.X + 26)},{Num(c.Y - 30)} {Num(c.X + 26)},{Num(c.Y + 18)} " +
            $"L {Num(c.X + 34)},{Num(c.Y + 26)} L {Num(c.X - 34)},{Num(c.Y + 26)} Z");
        dc.DrawGeometry(Brushes.White, null, body);
        dc.DrawEllipse(Brushes.White, null, new Point(c.X, c.Y + 34), 9, 9);
        dc.DrawEllipse(Brushes.White, null, new Point(c.X, c.Y - 42), 6, 6);
    }

    private static void DrawCursor(DrawingContext dc, Point tip, double scale)
    {
        // Klasik ok imleci: beyaz dolgu, siyah kenar.
        Point P(double x, double y) => new(tip.X + x * scale, tip.Y + y * scale);
        var arrow = Polygon(P(0, 0), P(0, 34), P(8, 26), P(14, 40), P(20, 37), P(14, 24), P(25, 24));
        dc.DrawGeometry(Brushes.White, new Pen(Brushes.Black, 2.5), arrow);
    }

    private static string Num(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    private static double EaseOut(double x) => 1 - Math.Pow(1 - x, 3);
    private static double EaseInOut(double x) => x < 0.5 ? 4 * x * x * x : 1 - Math.Pow(-2 * x + 2, 3) / 2;

    private static double EaseOutBack(double x)
    {
        const double c1 = 1.70158, c3 = c1 + 1;
        return 1 + c3 * Math.Pow(x - 1, 3) + c1 * Math.Pow(x - 1, 2);
    }

    // ---- Ortak ----

    private static BitmapSource Render(int width, int height, Action<DrawingContext> draw)
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen()) draw(dc);
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }

    private static void Save(BitmapSource bitmap, string path)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        var temp = path + ".yeni";
        using (var file = File.Create(temp)) encoder.Save(file);
        File.Move(temp, path, overwrite: true);
    }

    /// <summary>Logo arka planı gerçekten şeffaf mı? Köşelerin saydamlığına bakar.</summary>
    public static bool HasTransparentBackground(string imagePath)
    {
        var decoder = BitmapDecoder.Create(new Uri(imagePath), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];
        var bgra = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        int w = bgra.PixelWidth, h = bgra.PixelHeight;
        var pixel = new byte[4];
        var transparentCorners = 0;
        foreach (var (x, y) in new[] { (0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1) })
        {
            bgra.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
            if (pixel[3] < 128) transparentCorners++;
        }
        return transparentCorners >= 2;
    }
}
