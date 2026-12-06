namespace Kesitci.Core.Subtitles;

/// <summary>Uygulamaya gömülü yazı tiplerini ffmpeg'in okuyabileceği bir klasöre açar.</summary>
public static class FontStore
{
    public const string DirName = "fonts";

    public static void ExtractTo(string parentDir)
    {
        var dir = Path.Combine(parentDir, DirName);
        Directory.CreateDirectory(dir);
        var assembly = typeof(FontStore).Assembly;
        foreach (var font in SubtitleFonts.AllWithArabic)
        {
            using var resource = assembly.GetManifestResourceStream("Kesitci.Core.Fonts." + font.FileName)
                                 ?? throw new InvalidOperationException("Gömülü yazı tipi yok: " + font.FileName);
            var target = Path.Combine(dir, font.FileName);
            if (File.Exists(target) && new FileInfo(target).Length == resource.Length) continue;
            using var file = File.Create(target);
            resource.CopyTo(file);
        }
    }
}
