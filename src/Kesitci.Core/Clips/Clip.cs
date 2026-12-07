using Kesitci.Core.Text;

namespace Kesitci.Core.Clips;

/// <summary>kesit.json içeriği. Dosya adları klasöre göre göreli tutulur.</summary>
public sealed class ClipState
{
    public string Link { get; set; } = "";
    /// <summary>Kesit bilgisayardaki bir videodan alındıysa o videonun tam yolu (Link boş kalır).</summary>
    public string? SourceFile { get; set; }
    public string Start { get; set; } = "";
    public string End { get; set; } = "";
    public string Code { get; set; } = "";
    public int? CropX { get; set; }
    public int? ForegroundHeight { get; set; }
    public string HorizontalFile { get; set; } = "";
    public string? VerticalFile { get; set; }
    public string? TextFile { get; set; }

    /// <summary>Altyazı açıksa dikey videoya yakılır; satırlar klasördeki altyazi.json'da.</summary>
    public bool SubtitlesEnabled { get; set; }

    /// <summary>Kullanıcı kesiti bitirdi (metinle ya da metinsiz); açılışta "yarım kalan" diye önerilmez.</summary>
    public bool Finished { get; set; }
    public string? SubtitleFile { get; set; }
}

public sealed class Clip(string folder, ClipState state)
{
    public string Folder { get; set; } = folder;
    public ClipState State { get; } = state;

    public string BaseName => Path.GetFileNameWithoutExtension(State.HorizontalFile);
    public string HorizontalPath => Path.Combine(Folder, State.HorizontalFile);
    public string? VerticalPath => State.VerticalFile is null ? null : Path.Combine(Folder, State.VerticalFile);
    public string? TextPath => State.TextFile is null ? null : Path.Combine(Folder, State.TextFile);
    public string? SubtitlePath => State.SubtitleFile is null ? null : Path.Combine(Folder, State.SubtitleFile);
    public string SubtitleDataPath => Path.Combine(Folder, Subtitles.SubtitleDocument.FileName);
    public string TextDataPath => Path.Combine(Folder, Texts.TextOverlayDocument.FileName);

    /// <summary>Aynı kaynaktan alınan kesitleri tanımak için: YouTube linki ya da yerel dosya yolu.</summary>
    public string SourceKey => State.Link.Length > 0 ? State.Link : State.SourceFile ?? "";

    public bool HasVertical => VerticalPath is not null && File.Exists(VerticalPath);
    public bool HasText => TextPath is not null && File.Exists(TextPath);

    /// <summary>Panoya kopyalanacak dakika aralığı, ör. "13:39-14:39".</summary>
    public string MinutesText => $"{State.Start}-{State.End}";

    public static string VerticalFileName(string baseName) => baseName + " - dikey.mp4";

    public static string BuildCode(TimeSpan start, TimeSpan end) => $"{TimeParser.ToCode(start)}_{TimeParser.ToCode(end)}";
}
