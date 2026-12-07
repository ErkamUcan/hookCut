using System.Buffers.Binary;

namespace Kesitci.Core.Texts;

/// <summary>
/// Yazı tipi dosyasından genişlik ölçüsü okur (cmap + hmtx). Yazı katmanında kelimeleri tek tek yerleştirebilmek için
/// gerekir. libass'ın boyut kuralı: ASS'teki boyut, yazı tipinin (winAscent + winDescent) yüksekliğine eşittir;
/// bu yüzden em = boyut × unitsPerEm / (winAscent + winDescent). Harf çifti aralığı (kerning) yok sayılır.
/// </summary>
public sealed class FontMetrics
{
    private readonly Dictionary<int, int> _glyphOf;
    private readonly ushort[] _advance;
    private readonly int _unitsPerEm;
    private readonly int _assHeight;

    private FontMetrics(Dictionary<int, int> glyphOf, ushort[] advance, int unitsPerEm, int assHeight)
    {
        _glyphOf = glyphOf;
        _advance = advance;
        _unitsPerEm = unitsPerEm;
        _assHeight = assHeight;
    }

    /// <summary>Verilen ASS boyutunda 1 em kaç piksel.</summary>
    public double Em(double assSize) => assSize * _unitsPerEm / _assHeight;

    /// <summary>Metnin piksel genişliği (her harften sonra <paramref name="spacing"/> eklenir; libass \fsp gibi).</summary>
    public double Measure(string text, double assSize, double spacing = 0)
    {
        double units = 0;
        var count = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            units += Advance(rune.Value);
            count++;
        }
        return units * Em(assSize) / _unitsPerEm + spacing * count;
    }

    private int Advance(int codePoint)
    {
        var glyph = _glyphOf.TryGetValue(codePoint, out var g) ? g : 0;
        return _advance[Math.Min(glyph, _advance.Length - 1)];
    }

    public static FontMetrics Load(Stream stream)
    {
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return Parse(ms.ToArray());
    }

    public static FontMetrics Parse(byte[] data)
    {
        var tables = new Dictionary<string, int>();
        int numTables = U16(data, 4);
        for (var i = 0; i < numTables; i++)
        {
            var rec = 12 + i * 16;
            var tag = System.Text.Encoding.ASCII.GetString(data, rec, 4);
            tables[tag] = (int)U32(data, rec + 8);
        }

        var head = tables["head"];
        int unitsPerEm = U16(data, head + 18);

        var hhea = tables["hhea"];
        int numberOfHMetrics = U16(data, hhea + 34);
        int hheaHeight = (short)U16(data, hhea + 4) - (short)U16(data, hhea + 6);

        var assHeight = hheaHeight;
        if (tables.TryGetValue("OS/2", out var os2))
        {
            var winHeight = (short)U16(data, os2 + 74) + (short)U16(data, os2 + 76);
            if (winHeight > 0) assHeight = winHeight;
        }

        var maxp = tables["maxp"];
        int numGlyphs = U16(data, maxp + 4);
        var hmtx = tables["hmtx"];
        var advance = new ushort[Math.Max(1, numGlyphs)];
        ushort last = 0;
        for (var g = 0; g < advance.Length; g++)
        {
            if (g < numberOfHMetrics) last = U16(data, hmtx + g * 4);
            advance[g] = last;
        }

        return new FontMetrics(ParseCmap(data, tables["cmap"]), advance, unitsPerEm, assHeight);
    }

    private static Dictionary<int, int> ParseCmap(byte[] data, int cmap)
    {
        var map = new Dictionary<int, int>();
        int count = U16(data, cmap + 2);
        int best = -1, bestFormat = 0;
        for (var i = 0; i < count; i++)
        {
            var rec = cmap + 4 + i * 8;
            int platform = U16(data, rec), encoding = U16(data, rec + 2);
            var offset = cmap + (int)U32(data, rec + 4);
            int format = U16(data, offset);
            var unicode = platform == 0 || (platform == 3 && encoding is 1 or 10);
            if (!unicode) continue;
            if (format == 12 && bestFormat != 12) { best = offset; bestFormat = 12; }
            else if (format == 4 && bestFormat == 0) { best = offset; bestFormat = 4; }
        }
        if (best < 0) return map;

        if (bestFormat == 12)
        {
            var groups = U32(data, best + 12);
            for (var i = 0; i < groups; i++)
            {
                var g = best + 16 + i * 12;
                uint start = U32(data, g), end = U32(data, g + 4), glyph = U32(data, g + 8);
                for (var c = start; c <= end && c < 0x30000; c++) map[(int)c] = (int)(glyph + c - start);
            }
            return map;
        }

        int segX2 = U16(data, best + 6);
        var ends = best + 14;
        var starts = ends + segX2 + 2;
        var deltas = starts + segX2;
        var ranges = deltas + segX2;
        for (var s = 0; s < segX2 / 2; s++)
        {
            int end = U16(data, ends + s * 2), start = U16(data, starts + s * 2);
            var delta = (short)U16(data, deltas + s * 2);
            int rangeOffset = U16(data, ranges + s * 2);
            for (var c = start; c <= end && c != 0xFFFF; c++)
            {
                int glyph;
                if (rangeOffset == 0) glyph = (c + delta) & 0xFFFF;
                else
                {
                    var at = ranges + s * 2 + rangeOffset + (c - start) * 2;
                    glyph = U16(data, at);
                    if (glyph != 0) glyph = (glyph + delta) & 0xFFFF;
                }
                if (glyph != 0) map[c] = glyph;
            }
        }
        return map;
    }

    private static ushort U16(byte[] d, int at) => BinaryPrimitives.ReadUInt16BigEndian(d.AsSpan(at));
    private static uint U32(byte[] d, int at) => BinaryPrimitives.ReadUInt32BigEndian(d.AsSpan(at));
}
