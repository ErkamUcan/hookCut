namespace Kesitci.Core.Subtitles;

/// <summary>Uygulamaya gömülü yazı tiplerini ffmpeg'in okuyabileceği bir klasöre açar.</summary>
public static class FontStore
{
    public const string DirName = "fonts";

    public static Stream Open(SubtitleFont font) =>
        typeof(FontStore).Assembly.GetManifestResourceStream("Kesitci.Core.Fonts." + font.FileName)
        ?? throw new InvalidOperationException("Gömülü yazı tipi yok: " + font.FileName);

    public static void ExtractTo(string parentDir)
    {
        var dir = Path.Combine(parentDir, DirName);
        Directory.CreateDirectory(dir);
        foreach (var font in SubtitleFonts.Everything)
        {
            using var resource = Open(font);
            var target = Path.Combine(dir, font.FileName);
            if (File.Exists(target) && new FileInfo(target).Length == resource.Length) continue;
            using var file = File.Create(target);
            resource.CopyTo(file);
        }
    }
}
