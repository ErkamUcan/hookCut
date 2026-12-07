using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using Kesitci.Core.Subtitles;

namespace Kesitci.Core.Texts;

/// <summary>
/// Yazı katmanını ffmpeg'in ass filtresiyle çizilecek ASS dosyasına çevirir (1080x1920).
/// Animasyonlar kare kare (30 fps) hesaplanır: her kare için her parçanın konumu, saydamlığı, bulanıklığı, ölçeği yazılır;
/// değişmeyen ardışık kareler tek olayda birleşir. Böylece CSS'teki yumuşak eğriler (ease-out) birebir uygulanır.
/// Kelimeler yazı tipi ölçüleriyle tek tek yerleştirilir (kelime kelime yükselme, vurgu kalemi).
/// </summary>
public static class TextAssBuilder
{
    private const double Fps = 30;
    private const double Width = 1080, Height = 1920;
    private const double MaxTextWidth = 920, LeftMargin = 86;
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly ConcurrentDictionary<string, FontMetrics> MetricsCache = new();

    /// <summary>Gösterilecek yazı yoksa null (filtreye ass eklenmez).</summary>
    public static string? Build(IReadOnlyList<TextOverlay> overlays)
    {
        var visible = overlays.Where(o => o.Text.Trim().Length > 0).ToList();
        if (visible.Count == 0) return null;

        var sb = new StringBuilder();
        sb.AppendLine("[Script Info]");
        sb.AppendLine("ScriptType: v4.00+");
        sb.AppendLine("PlayResX: 1080");
        sb.AppendLine("PlayResY: 1920");
        sb.AppendLine("WrapStyle: 2");
        sb.AppendLine("ScaledBorderAndShadow: yes");
        sb.AppendLine();
        sb.AppendLine("[V4+ Styles]");
        sb.AppendLine("Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, " +
                      "Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding");
        sb.AppendLine("Style: Yazi,Montserrat ExtraBold,80,&H00FFFFFF,&H00FFFFFF,&H00000000,&H00000000,0,0,0,0,100,100,0,0,1,0,0,5,0,0,0,1");
        sb.AppendLine();
        sb.AppendLine("[Events]");
        sb.AppendLine("Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text");

        for (var i = 0; i < visible.Count; i++) Emit(sb, visible[i], layerBase: i * 20);
        return sb.ToString();
    }

    // ---- Parçalar ve olay yazımı ----

    private sealed class Piece
    {
        public string Text = "";
        public bool Drawing;
        public SubtitleFont Font = SubtitleFonts.All[0];
        public double Size;
        public double X, Y;
        public double Alpha = 1, Blur, Scale = 1, Spacing;
        public string Color = "#FFFFFF";
        public (double X1, double Y1, double X2, double Y2)? Clip;
        /// <summary>0 = gölgesiz; 1 = tam yumuşak gölge.</summary>
        public double Shadow = 1;
        public int Layer;
        /// <summary>Daktilo: yalnızca ilk bu kadar harf görünür (null = hepsi).</summary>
        public int? Reveal;
    }

    private sealed record Timeline(double TotalMs, Func<double, List<Piece>> Frame);

    private static void Emit(StringBuilder sb, TextOverlay o, int layerBase)
    {
        var timeline = Compose(o);
        var frames = (int)Math.Ceiling(timeline.TotalMs / 1000 * Fps);
        string?[]? previous = null;
        double[]? runStart = null;

        void Flush(int track, double endSeconds)
        {
            if (previous![track] is { } body && runStart![track] < endSeconds)
                sb.AppendLine(body.Replace("{START}", AssBuilder.Time(o.Start + runStart[track]))
                    .Replace("{END}", AssBuilder.Time(o.Start + endSeconds)));
        }

        for (var n = 0; n <= frames; n++)
        {
            var t = Math.Min(n / Fps, timeline.TotalMs / 1000);
            var pieces = n == frames ? null : timeline.Frame(t * 1000);
            var bodies = pieces?.SelectMany(p => Render(p, layerBase)).ToArray();
            if (previous is null)
            {
                previous = bodies;
                runStart = new double[bodies!.Length];
                continue;
            }
            for (var k = 0; k < previous.Length; k++)
            {
                var current = bodies?[k];
                if (current == previous[k]) continue;
                Flush(k, t);
                previous[k] = current;
                runStart![k] = t;
            }
        }
    }

    /// <summary>Bir parçanın olay satırları: önce gölge katmanı, sonra kendisi (görünmüyorsa null).</summary>
    private static IEnumerable<string?> Render(Piece p, int layerBase)
    {
        var visible = p.Alpha > 0.004 && (p.Clip is not { } c || (c.X2 - c.X1 > 0.5 && c.Y2 - c.Y1 > 0.5));
        yield return visible && p.Shadow > 0.01
            ? Line(p, layerBase + p.Layer * 2, shadow: true)
            : null;
        yield return visible ? Line(p, layerBase + p.Layer * 2 + 1, shadow: false) : null;
    }

    private static string Line(Piece p, int layer, bool shadow)
    {
        var alpha = shadow ? p.Alpha * 0.55 * p.Shadow : p.Alpha;
        var a = AlphaHex(alpha);
        var x = p.X;
        var y = p.Y + (shadow ? Math.Max(3, p.Size * 0.05) : 0);
        var color = shadow ? "&H000000&" : BgrColor(p.Color);
        var blur = p.Blur + (shadow ? Math.Max(6, p.Size * 0.12) : 0);

        var tags = new StringBuilder();
        if (p.Drawing)
        {
            tags.Append(CultureInfo.InvariantCulture, $"\\an7\\pos({F(x)},{F(y)})\\bord0\\shad0\\1c{color}\\alpha&H{a}&");
            if (blur > 0.05) tags.Append("\\blur").Append(F(blur));
            AppendClip(tags, p.Clip, shadow ? y - p.Y : 0);
            tags.Append("\\p1");
            return $"Dialogue: {layer},{{START}},{{END}},Yazi,,0,0,0,,{{{tags}}}{p.Text}{{\\p0}}";
        }

        tags.Append(CultureInfo.InvariantCulture,
            $"\\an5\\pos({F(x)},{F(y)})\\fn{p.Font.AssName}\\fs{F(p.Size)}\\b{(p.Font.Bold ? 1 : 0)}\\i{(p.Font.Italic ? 1 : 0)}" +
            $"\\bord0\\shad0\\1c{color}\\alpha&H{a}&");
        if (blur > 0.05) tags.Append("\\blur").Append(F(blur));
        if (Math.Abs(p.Scale - 1) > 0.0005) tags.Append("\\fscx").Append(F(p.Scale * 100)).Append("\\fscy").Append(F(p.Scale * 100));
        if (Math.Abs(p.Spacing) > 0.05) tags.Append("\\fsp").Append(F(p.Spacing));
        AppendClip(tags, p.Clip, shadow ? y - p.Y : 0);

        string body;
        if (p.Reveal is { } reveal)
        {
            var runes = p.Text.EnumerateRunes().Select(r => r.ToString()).ToList();
            var shown = string.Concat(runes.Take(reveal));
            var hidden = string.Concat(runes.Skip(reveal));
            body = Escape(shown) + (hidden.Length > 0 ? "{\\alpha&HFF&}" + Escape(hidden) : "");
        }
        else body = Escape(p.Text);
        return $"Dialogue: {layer},{{START}},{{END}},Yazi,,0,0,0,,{{{tags}}}{body}";
    }

    private static void AppendClip(StringBuilder tags, (double X1, double Y1, double X2, double Y2)? clip, double dy)
    {
        if (clip is not { } c) return;
        tags.Append(CultureInfo.InvariantCulture, $"\\clip({I(c.X1)},{I(c.Y1 + dy)},{I(c.X2)},{I(c.Y2 + dy)})");
    }

    private static string Escape(string text) => text.Replace('{', '(').Replace('}', ')').Replace('\\', '/');
    private static string F(double v) => Math.Round(v, 1).ToString("0.#", CultureInfo.InvariantCulture);
    private static string I(double v) => ((int)Math.Round(v)).ToString(CultureInfo.InvariantCulture);
    private static string AlphaHex(double alpha) => ((int)Math.Round((1 - Math.Clamp(alpha, 0, 1)) * 255)).ToString("X2");

    private static string BgrColor(string hex)
    {
        if (!AssColor.IsValidHex(hex)) hex = "#FFFFFF";
        return $"&H{hex[5..7]}{hex[3..5]}{hex[1..3]}&".ToUpperInvariant();
    }

    private static string Mix(string from, string to, double t)
    {
        if (!AssColor.IsValidHex(from)) from = "#FFFFFF";
        if (!AssColor.IsValidHex(to)) to = "#FFFFFF";
        int C(string h, int i) => Convert.ToInt32(h.Substring(i, 2), 16);
        string M(int i) => ((int)Math.Round(C(from, i) + (C(to, i) - C(from, i)) * Math.Clamp(t, 0, 1))).ToString("X2");
        return "#" + M(1) + M(3) + M(5);
    }

    // ---- Eğriler (demodaki CSS eğrilerinin aynısı) ----

    private static readonly Func<double, double> EaseOut = Bezier(0.22, 1, 0.36, 1);
    private static readonly Func<double, double> EaseExpo = Bezier(0.16, 1, 0.3, 1);
    private static readonly Func<double, double> EaseIn = Bezier(0.42, 0, 1, 1);
    private static readonly Func<double, double> EaseInStrong = Bezier(0.7, 0, 0.84, 0);
    private static readonly Func<double, double> EaseInOut = Bezier(0.42, 0, 0.58, 1);
    private static readonly Func<double, double> EaseSheen = Bezier(0.45, 0, 0.25, 1);

    /// <summary>CSS cubic-bezier(x1, y1, x2, y2): x'ten t'yi ikiye bölmeyle bulur, y'yi döndürür.</summary>
    public static Func<double, double> Bezier(double x1, double y1, double x2, double y2) => x =>
    {
        if (x <= 0) return 0;
        if (x >= 1) return 1;
        double Sample(double a, double b, double t) => 3 * a * t * (1 - t) * (1 - t) + 3 * b * t * t * (1 - t) + t * t * t;
        double lo = 0, hi = 1, mid = x;
        for (var i = 0; i < 40; i++)
        {
            mid = (lo + hi) / 2;
            if (Sample(x1, x2, mid) < x) lo = mid; else hi = mid;
        }
        return Sample(y1, y2, mid);
    };

    private static double Tw(double t, double delay, double duration, Func<double, double> ease) =>
        duration <= 0 ? (t >= delay ? 1 : 0) : ease(Math.Clamp((t - delay) / duration, 0, 1));

    // ---- Yerleşim ----

    private sealed record WordBox(string Text, double Width, double Cx);
    private sealed record LineBox(string Text, List<WordBox> Words, double Width, double Left, double Cy)
    {
        public double Cx => Left + Width / 2;
        public double Right => Left + Width;
    }

    public static FontMetrics Metrics(SubtitleFont font) =>
        MetricsCache.GetOrAdd(font.FileName, _ =>
        {
            using var stream = FontStore.Open(font);
            return FontMetrics.Load(stream);
        });

    /// <summary>Metni kelimelere böler, en fazla genişliğe göre satırlara sarar ve her kelimenin yatay merkezini hesaplar.</summary>
    private static List<LineBox> Layout(string text, FontMetrics m, double size, double spacing, double firstCy, double lineHeight,
        double? left = null, double maxWidth = MaxTextWidth)
    {
        var space = m.Measure(" ", size, spacing);
        var rows = new List<List<(string Word, double W)>>();
        foreach (var paragraph in text.Replace("\r", "").Split('\n'))
        {
            var row = new List<(string, double)>();
            double rowWidth = 0;
            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var w = m.Measure(word, size, spacing);
                if (row.Count > 0 && rowWidth + space + w > maxWidth)
                {
                    rows.Add(row);
                    row = [];
                    rowWidth = 0;
                }
                rowWidth += (row.Count > 0 ? space : 0) + w;
                row.Add((word, w));
            }
            if (row.Count > 0) rows.Add(row);
        }

        var lines = new List<LineBox>();
        for (var i = 0; i < rows.Count; i++)
        {
            var width = rows[i].Sum(r => r.W) + space * (rows[i].Count - 1);
            var lineLeft = left ?? (Width - width) / 2;
            var x = lineLeft;
            var words = new List<WordBox>();
            foreach (var (word, w) in rows[i])
            {
                words.Add(new WordBox(word, w, x + w / 2));
                x += w + space;
            }
            lines.Add(new LineBox(string.Join(' ', rows[i].Select(r => r.Word)), words, width, lineLeft, firstCy + i * lineHeight));
        }
        return lines;
    }

    private static double FirstCy(double centerY, int count, double lineHeight) => centerY - (count - 1) * lineHeight / 2;

    private static string Upper(string text) => text.ToUpper(Turkish);

    // ---- Animasyonlar ----

    private static Timeline Compose(TextOverlay o)
    {
        var k = TextAnimations.DurationFactor(o.Speed);
        var font = SubtitleFonts.FindForText(o.Font);
        var m = Metrics(font);
        var size = Math.Clamp(o.Size, TextOverlay.MinSize, TextOverlay.MaxSize);
        // Yerleşim em ile: ASS boyutu yazı tipine göre 1,3–1,8 em eder (libass kuralı), satır aralığı em'e göre.
        var E = m.Em(size);
        var y0 = Math.Clamp(o.Y, TextOverlay.MinY, TextOverlay.MaxY);
        var text = o.Text.Trim();
        var sub = o.SubText.Trim();
        var userMs = Math.Max(0.5, o.Duration) * 1000;

        double Total(double din, double dout) => Math.Max(userMs, din + dout + 300);

        Piece TextPiece(string t, double x, double y, SubtitleFont f, double s, string color, int layer = 1) =>
            new() { Text = t, X = x, Y = y, Font = f, Size = s, Color = color, Layer = layer };

        switch (o.Animation)
        {
            case TextAnimation.WordRise:
            {
                var lh = E * 1.2;
                var lines = Layout(text, m, size, 0, 0, lh);
                lines = Layout(text, m, size, 0, FirstCy(y0, lines.Count, lh), lh);
                var words = lines.SelectMany(l => l.Words.Select(w => (w, l.Cy))).ToList();
                double stagger = 85 * k, dur = 560 * k, outStagger = 30 * k, outDur = 380 * k;
                var din = dur + stagger * (words.Count - 1);
                var dout = outDur + outStagger * (words.Count - 1);
                var total = Total(din, dout);
                return new(total, t => words.Select((x, i) =>
                {
                    var p = Tw(t, i * stagger, dur, EaseOut);
                    var q = Tw(t, total - dout + i * outStagger, outDur, EaseIn);
                    var piece = TextPiece(x.w.Text, x.w.Cx, x.Cy + E * 0.55 * (1 - p) - E * 0.3 * q, font, size, o.Color);
                    piece.Alpha = p * (1 - q);
                    piece.Blur = 6 * (1 - p);
                    return piece;
                }).ToList());
            }

            case TextAnimation.MaskReveal:
            {
                var lh = E * 1.02;
                var upper = Upper(text);
                var count = Layout(upper, m, size, 0, 0, lh).Count;
                var lines = Layout(upper, m, size, 0, FirstCy(y0, count, lh), lh);
                double stagger = 130 * k, dur = 800 * k, outStagger = 60 * k, outDur = 450 * k;
                var din = dur + stagger * (lines.Count - 1);
                var dout = outDur + outStagger * (lines.Count - 1);
                var total = Total(din, dout);
                return new(total, t => lines.Select((l, i) =>
                {
                    var p = Tw(t, i * stagger, dur, EaseExpo);
                    var q = Tw(t, total - dout + i * outStagger, outDur, EaseInStrong);
                    var shift = lh * 1.08;
                    var piece = TextPiece(l.Text, l.Cx, l.Cy + shift * (1 - p) - shift * q, font, size, o.Color);
                    piece.Clip = (0, l.Cy - lh * 0.56, Width, l.Cy + lh * 0.56);
                    return piece;
                }).ToList());
            }

            case TextAnimation.TrackingIn:
            {
                var em = m.Em(size);
                double finalSp = 0.06 * em, startSp = 0.7 * em;
                var lh = E * 1.0;
                var subSize = size * 0.36;
                var subSp = 0.3 * m.Em(subSize);
                var subLh = subSize * 1.25;
                var mainText = Upper(text);
                var subText = Upper(sub);
                var mainCount = Layout(mainText, m, size, finalSp, 0, lh).Count;
                var subCount = subText.Length > 0 ? Layout(subText, m, subSize, subSp, 0, subLh).Count : 0;
                var gap = subCount > 0 ? E * 0.3 : 0;
                var blockH = mainCount * lh + gap + subCount * subLh;
                var top = y0 - blockH / 2;
                var mainLines = Layout(mainText, m, size, finalSp, top + lh / 2, lh);
                var subLines = subCount > 0 ? Layout(subText, m, subSize, subSp, top + mainCount * lh + gap + subLh / 2, subLh) : [];
                double dur = 1100 * k, subDelay = 550 * k, subDur = 600 * k, dout = 350 * k;
                var total = Total(Math.Max(dur, subDelay + subDur), dout);
                return new(total, t =>
                {
                    var p = Tw(t, 0, dur, EaseExpo);
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var ps = Tw(t, subDelay, subDur, EaseOut);
                    var list = mainLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, Width / 2, l.Cy, font, size, o.Color);
                        piece.Spacing = finalSp + (startSp - finalSp) * (1 - p);
                        piece.Alpha = p * (1 - q);
                        piece.Blur = 8 * (1 - p);
                        return piece;
                    }).ToList();
                    list.AddRange(subLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, Width / 2, l.Cy + 12 * (1 - ps), font, subSize, o.Color);
                        piece.Spacing = subSp;
                        piece.Alpha = 0.85 * ps * (1 - q);
                        return piece;
                    }));
                    return list;
                });
            }

            case TextAnimation.Settle:
            {
                var lh = E * 1.05;
                var upper = Upper(text);
                var count = Layout(upper, m, size, 0, 0, lh).Count;
                var lines = Layout(upper, m, size, 0, FirstCy(y0, count, lh), lh);
                double dur = 750 * k, dout = 350 * k;
                var total = Total(dur, dout);
                return new(total, t =>
                {
                    var p = Tw(t, 0, dur, EaseExpo);
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var s = (1.09 - 0.09 * p) * (1 - 0.03 * q);
                    return lines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, Width / 2, y0 + (l.Cy - y0) * s, font, size, o.Color);
                        piece.Scale = s;
                        piece.Alpha = p * (1 - q);
                        return piece;
                    }).ToList();
                });
            }

            case TextAnimation.Marker:
            {
                var lh = E * 1.3;
                var count = Layout(text, m, size, 0, 0, lh).Count;
                var lines = Layout(text, m, size, 0, FirstCy(y0, count, lh), lh);
                var marked = FindHighlight(lines, o.HighlightWord);
                double fade = 450 * k, delay = 600 * k, sweep = 650 * k, dout = 350 * k;
                var total = Total(delay + sweep, dout);
                var pad = 0.18 * m.Em(size);
                var markedLine = marked.Count > 0 ? lines.First(l => l.Words.Contains(marked[0])) : null;
                var x1 = marked.Count > 0 ? marked.Min(w => w.Cx - w.Width / 2) - pad : 0;
                var x2 = marked.Count > 0 ? marked.Max(w => w.Cx + w.Width / 2) + pad : 0;
                var by1 = (markedLine?.Cy ?? 0) - size * 0.36;
                var by2 = (markedLine?.Cy ?? 0) + size * 0.34;
                var dark = "#111111";
                return new(total, t =>
                {
                    var p = Tw(t, 0, fade, EaseOut);
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var sw = Tw(t, delay, sweep, EaseExpo);
                    var ink = Math.Clamp((Tw(t, delay, sweep, x => x) - 0.4) / 0.6, 0, 1);
                    var list = new List<Piece>();
                    var box = new Piece
                    {
                        Drawing = true, Text = Rect(x2 - x1, by2 - by1), X = x1, Y = by1, Color = o.AccentColor,
                        Alpha = marked.Count > 0 ? p * (1 - q) : 0, Shadow = 0, Layer = 0,
                        Clip = (x1, by1 - 2, x1 + (x2 - x1) * sw, by2 + 2),
                    };
                    list.Add(box);
                    foreach (var l in lines)
                        foreach (var w in l.Words)
                        {
                            var isMarked = marked.Contains(w);
                            var piece = TextPiece(w.Text, w.Cx, l.Cy, font, size, isMarked ? Mix(o.Color, dark, ink) : o.Color);
                            piece.Alpha = p * (1 - q);
                            if (isMarked) piece.Shadow = 1 - ink;
                            list.Add(piece);
                        }
                    return list;
                });
            }

            case TextAnimation.CinemaTitle:
            {
                var em = m.Em(size);
                var upper = Upper(text);
                var lh = E * 1.3;
                var subFont = SubtitleFonts.FindForText(font.Key == "cormorant" ? "cormorant-italik" : font.Key);
                var subSize = size * 0.72;
                var subLh = subSize * 1.2;
                var count = Layout(upper, m, size, 0.44 * em, 0, lh).Count;
                var subCount = sub.Length > 0 ? Layout(sub, Metrics(subFont), subSize, 0.08 * em, 0, subLh).Count : 0;
                var gap = subCount > 0 ? E * 0.35 : 0;
                var top = y0 - (count * lh + gap + subCount * subLh) / 2;
                var lines = Layout(upper, m, size, 0.44 * em, top + lh / 2, lh);
                var subLines = subCount > 0 ? Layout(sub, Metrics(subFont), subSize, 0.08 * em, top + count * lh + gap + subLh / 2, subLh) : [];
                double din = 2000 * k, dout = 1200 * k;
                var total = Total(din, dout);
                return new(total, t =>
                {
                    var p = Tw(t, 0, din, EaseInOut);
                    var q = Tw(t, total - dout, dout, EaseInOut);
                    var spread = Math.Clamp(t / (total - dout), 0, 1);
                    var a = p * (1 - q);
                    var list = new List<Piece>
                    {
                        new() { Drawing = true, Text = Rect(Width, Height), X = 0, Y = 0, Color = "#000000", Alpha = 0.5 * a, Shadow = 0, Layer = 0 },
                    };
                    list.AddRange(lines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, Width / 2, l.Cy, font, size, o.Color);
                        piece.Spacing = (0.32 + 0.12 * spread) * em;
                        piece.Alpha = a;
                        piece.Shadow = 0.5;
                        return piece;
                    }));
                    list.AddRange(subLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, Width / 2, l.Cy, subFont, subSize, o.Color);
                        piece.Spacing = 0.08 * em;
                        piece.Alpha = 0.7 * a;
                        piece.Shadow = 0.5;
                        return piece;
                    }));
                    return list;
                });
            }

            case TextAnimation.LowerThird:
            {
                var lh = E * 1.15;
                var roleFont = SubtitleFonts.FindForText("poppins");
                var roleSize = size * 0.58;
                var roleLh = roleSize * 1.3;
                var count = Layout(text, m, size, 0, 0, lh, LeftMargin).Count;
                var lines = Layout(text, m, size, 0, FirstCy(y0, count, lh), lh, LeftMargin);
                var nameTop = lines[0].Cy - lh / 2;
                var nameBottom = lines[^1].Cy + lh / 2;
                var roleLines = sub.Length > 0
                    ? Layout(sub, Metrics(roleFont), roleSize, 0, nameBottom + E * 0.12 + roleLh / 2, roleLh, LeftMargin)
                    : [];
                var ruleY = nameTop - E * 0.22 - 6;
                double ruleDur = 600 * k, nameDelay = 250 * k, nameDur = 700 * k, roleDelay = 600 * k, roleDur = 600 * k, dout = 400 * k;
                var total = Total(Math.Max(nameDelay + nameDur, roleDelay + roleDur), dout);
                const double ruleWidth = 260;
                return new(total, t =>
                {
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var pr = Tw(t, 0, ruleDur, EaseExpo);
                    var pn = Tw(t, nameDelay, nameDur, EaseExpo);
                    var pro = Tw(t, roleDelay, roleDur, EaseOut);
                    var list = new List<Piece>
                    {
                        new()
                        {
                            Drawing = true, Text = Rect(ruleWidth, 6), X = LeftMargin, Y = ruleY, Color = o.AccentColor,
                            Alpha = 1 - q, Clip = (LeftMargin, ruleY - 1, LeftMargin + ruleWidth * pr, ruleY + 7), Layer = 0, Size = 40,
                        },
                    };
                    list.AddRange(lines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy + lh * (1 - pn), font, size, o.Color);
                        piece.Alpha = 1 - q;
                        piece.Clip = (0, l.Cy - lh / 2, Width, l.Cy + lh / 2);
                        return piece;
                    }));
                    list.AddRange(roleLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy + 12 * (1 - pro), roleFont, roleSize, o.Color);
                        piece.Alpha = 0.85 * pro * (1 - q);
                        return piece;
                    }));
                    return list;
                });
            }

            case TextAnimation.LightSweep:
            {
                var lh = E * 1.0;
                var count = Layout(text, m, size, 0, 0, lh).Count;
                var lines = Layout(text, m, size, 0, FirstCy(y0, count, lh), lh);
                var left = lines.Min(l => l.Left);
                var right = lines.Max(l => l.Right);
                var w = Math.Max(1, right - left);
                var top = lines[0].Cy - lh / 2;
                var bottom = lines[^1].Cy + lh / 2;
                double fade = 800 * k, delay = 650 * k, sheen = 1500 * k, dout = 500 * k;
                var total = Total(delay + sheen, dout);
                double[] bands = [0.24, 0.14, 0.06];
                return new(total, t =>
                {
                    var p = Tw(t, 0, fade, EaseOut);
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var ps = Tw(t, delay, sheen, EaseSheen);
                    var bx = left - 0.3 * w + 1.6 * w * ps;
                    var active = ps > 0 && ps < 1;
                    var list = new List<Piece>();
                    foreach (var l in lines)
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy, font, size, o.Color, layer: 0);
                        piece.Alpha = p * (1 - q);
                        list.Add(piece);
                        for (var b = 0; b < bands.Length; b++)
                        {
                            var half = bands[b] * w / 2;
                            var light = TextPiece(l.Text, l.Cx, l.Cy, font, size, o.AccentColor, layer: 1 + b);
                            light.Alpha = active ? 0.45 * p * (1 - q) : 0;
                            light.Shadow = 0;
                            light.Clip = (bx - half, top, bx + half, bottom);
                            list.Add(light);
                        }
                    }
                    return list;
                });
            }

            case TextAnimation.Quote:
            {
                var lh = E * 1.3;
                var markFont = SubtitleFonts.FindForText("cormorant");
                var markSize = size * 2.6;
                var byFont = SubtitleFonts.FindForText("poppins");
                var bySize = size * 0.42;
                var bySp = 0.14 * Metrics(byFont).Em(bySize);
                var byText = Upper(sub);
                var count = Layout(text, m, size, 0, 0, lh).Count;
                var markH = E * 1.4;
                var gap = byText.Length > 0 ? E * 0.5 : 0;
                var byLh = bySize * 1.3;
                var byCount = byText.Length > 0 ? Layout(byText, Metrics(byFont), bySize, bySp, 0, byLh).Count : 0;
                var top = y0 - (markH + count * lh + gap + byCount * byLh) / 2;
                var lines = Layout(text, m, size, 0, top + markH + lh / 2, lh);
                var byLines = byCount > 0 ? Layout(byText, Metrics(byFont), bySize, bySp, top + markH + count * lh + gap + byLh / 2, byLh) : [];
                // Büyük tırnak işareti satır kutusunun üst kısmında durur; kutu ortası aşağı kaydırılır.
                var markCy = top + markSize * 0.36;
                double markDur = 900 * k, lineDelay = 250 * k, lineStagger = 380 * k, lineDur = 1000 * k, byDur = 700 * k, dout = 700 * k;
                var byDelay = lineDelay + lineStagger * lines.Count + 240 * k;
                var total = Total(Math.Max(lineDelay + lineStagger * (lines.Count - 1) + lineDur, byDelay + byDur), dout);
                return new(total, t =>
                {
                    var q = Tw(t, total - dout, dout, EaseInOut);
                    var pm = Tw(t, 0, markDur, EaseOut);
                    var mark = TextPiece("“", Width / 2, markCy + 20 * (1 - pm), markFont, markSize, o.Color);
                    mark.Alpha = 0.35 * pm * (1 - q);
                    mark.Shadow = 0.4;
                    var list = new List<Piece> { mark };
                    list.AddRange(lines.Select((l, i) =>
                    {
                        var p = Tw(t, lineDelay + i * lineStagger, lineDur, EaseOut);
                        var piece = TextPiece(l.Text, l.Cx, l.Cy + 14 * (1 - p), font, size, o.Color);
                        piece.Alpha = p * (1 - q);
                        piece.Blur = 16 * (1 - p);
                        return piece;
                    }));
                    var pb = Tw(t, byDelay, byDur, EaseOut);
                    list.AddRange(byLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy, byFont, bySize, o.Color);
                        piece.Spacing = bySp;
                        piece.Alpha = 0.75 * pb * (1 - q);
                        return piece;
                    }));
                    return list;
                });
            }

            case TextAnimation.Stamp:
            {
                var upper = Upper(text);
                var lh = E * 1.4;
                var sp = 0.08 * m.Em(size);
                var count = Layout(upper, m, size, sp, 0, lh, LeftMargin).Count;
                var lines = Layout(upper, m, size, sp, FirstCy(y0, count, lh), lh, LeftMargin);
                var subSize = size * 0.76;
                var subText = Upper(sub);
                var subLines = subText.Length > 0
                    ? Layout(subText, m, subSize, 0.08 * m.Em(subSize), lines[^1].Cy + lh * 0.5 + subSize * 0.65, subSize * 1.3, LeftMargin)
                    : [];
                var chars = lines.Sum(l => l.Text.EnumerateRunes().Count());
                double perChar = 70 * k, blink = 900 * k, subDur = 600 * k, dout = 400 * k;
                var subDelay = Math.Max(900 * k, chars * perChar + 150 * k);
                var total = Total(subDelay + subDur, dout);
                var em = m.Em(size);
                var last = lines[^1];
                return new(total, t =>
                {
                    var q = Tw(t, total - dout, dout, EaseIn);
                    var typed = (int)Math.Floor(t / perChar) + 1;
                    var list = new List<Piece>();
                    var before = 0;
                    foreach (var l in lines)
                    {
                        var n = l.Text.EnumerateRunes().Count();
                        var piece = TextPiece(l.Text, l.Cx, l.Cy, font, size, o.Color);
                        piece.Spacing = sp;
                        piece.Reveal = Math.Clamp(typed - before, 0, n);
                        piece.Alpha = piece.Reveal == 0 ? 0 : 1 - q;
                        before += n;
                        list.Add(piece);
                    }
                    var on = t % blink < blink / 2;
                    var caretW = 0.55 * em;
                    var caretH = size * 0.62;
                    list.Add(new Piece
                    {
                        Drawing = true, Text = Rect(caretW, caretH), X = last.Right + 0.1 * em, Y = last.Cy - caretH / 2,
                        Color = o.Color, Alpha = on ? 0.9 * (1 - q) : 0, Size = size,
                    });
                    var ps = Tw(t, subDelay, subDur, EaseOut);
                    list.AddRange(subLines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy, font, subSize, o.Color);
                        piece.Spacing = 0.08 * m.Em(subSize);
                        piece.Alpha = 0.7 * ps * (1 - q);
                        return piece;
                    }));
                    return list;
                });
            }

            default: // BlurIn
            {
                var lh = E * 1.15;
                var count = Layout(text, m, size, 0, 0, lh).Count;
                var lines = Layout(text, m, size, 0, FirstCy(y0, count, lh), lh);
                double din = 900 * k, dout = 450 * k;
                var total = Total(din, dout);
                return new(total, t =>
                {
                    var p = Tw(t, 0, din, EaseOut);
                    var q = Tw(t, total - dout, dout, EaseIn);
                    return lines.Select(l =>
                    {
                        var piece = TextPiece(l.Text, l.Cx, l.Cy + 14 * (1 - p), font, size, o.Color);
                        piece.Alpha = p * (1 - q);
                        piece.Blur = 16 * (1 - p) + 8 * q;
                        return piece;
                    }).ToList();
                });
            }
        }
    }

    private static string Rect(double w, double h) =>
        string.Create(CultureInfo.InvariantCulture, $"m 0 0 l {I(w)} 0 {I(w)} {I(h)} 0 {I(h)}");

    /// <summary>Vurgulanacak kelime(ler): yazılan ifadeyle eşleşen ilk ardışık kelimeler; yoksa son kelime.</summary>
    private static List<WordBox> FindHighlight(List<LineBox> lines, string phrase)
    {
        var words = lines.SelectMany(l => l.Words).ToList();
        if (words.Count == 0) return [];
        static string Norm(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLower(Turkish);
        var targets = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Norm).Where(s => s.Length > 0).ToList();
        if (targets.Count > 0)
        {
            for (var i = 0; i + targets.Count <= words.Count; i++)
            {
                if (!targets.Select((tw, j) => Norm(words[i + j].Text) == tw).All(x => x)) continue;
                var line = lines.First(l => l.Words.Contains(words[i]));
                return words.Skip(i).Take(targets.Count).Where(line.Words.Contains).ToList();
            }
        }
        return [words[^1]];
    }
}
