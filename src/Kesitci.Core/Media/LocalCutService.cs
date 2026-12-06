using System.Globalization;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public sealed record LocalCutRequest(string Source, TimeSpan Start, TimeSpan End, bool ToSourceEnd, string Folder, string FileBaseName);

public interface ILocalCutService
{
    /// <summary>Bilgisayardaki bir videodan kesiti mp4 olarak çıkarır ve oluşan dosyanın tam yolunu döndürür.</summary>
    Task<string> CutAsync(LocalCutRequest request, IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Oynatıcının açamadığı biçimler (ör. bazı mkv/avi) için önizlemede kullanılacak sesi m4a olarak çıkarır.</summary>
    Task ExtractPreviewAudioAsync(string source, string outputM4a, CancellationToken ct);
}

/// <summary>Kullanıcının girdiği aralığı videonun gerçek süresine göre yorumlar.</summary>
public static class LocalCutRange
{
    /// <summary>
    /// Boş başlangıç = videonun başı, boş bitiş = videonun sonu. Bitiş videodan uzunsa sona çekilir.
    /// Hata varsa kullanıcıya gösterilecek Türkçe mesajı döndürür.
    /// </summary>
    public static string? Resolve(TimeSpan? start, TimeSpan? end, TimeSpan duration,
        out TimeSpan resolvedStart, out TimeSpan resolvedEnd, out bool toSourceEnd)
    {
        resolvedStart = start ?? TimeSpan.Zero;
        // Kod ve dakika metni tam saniyeyle çalışır; videonun son kesirli saniyesi yine de alınır (toSourceEnd).
        var whole = TimeSpan.FromSeconds(Math.Floor(duration.TotalSeconds));
        toSourceEnd = end is null || end.Value >= whole;
        resolvedEnd = toSourceEnd ? whole : end!.Value;

        if (resolvedStart >= whole)
            return string.Format(Strings.LocalStartAfterEnd, Text.TimeParser.Format(whole));
        if (resolvedEnd <= resolvedStart)
            return Strings.EndBeforeStart;
        return null;
    }
}

public sealed class LocalCutService(IToolLocator tools, ProcessRunner runner, IAppLog log) : ILocalCutService
{
    public async Task<string> CutAsync(LocalCutRequest request, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var output = Path.Combine(request.Folder, request.FileBaseName + ".mp4");

        // -ss ve -to girdi seçeneği: ikisi de kaynak videonun zamanına göre. Hızlı arar; yeniden kodlandığı için
        // kesim yine kare doğruluğundadır.
        var args = new List<string> { "-hide_banner", "-nostdin", "-nostats", "-y" };
        if (request.Start > TimeSpan.Zero) args.AddRange(["-ss", Seconds(request.Start)]);
        if (!request.ToSourceEnd) args.AddRange(["-to", Seconds(request.End)]);
        args.AddRange(
        [
            "-i", request.Source,
            "-map", "0:v:0", "-map", "0:a:0?",
            "-c:v", "libx264", "-crf", "18", "-preset", "veryfast", "-pix_fmt", "yuv420p",
            "-c:a", "aac", "-b:a", "192k",
            "-movflags", "+faststart",
            "-progress", "pipe:1",
            output,
        ]);

        var totalUs = Math.Max(1, (request.End - request.Start).TotalMicroseconds);
        progress.Report(new TaskProgress(0, string.Format(Strings.LocalCutProgress, 0)));

        void OnLine(string line)
        {
            if (line.StartsWith("out_time_us=", StringComparison.Ordinal) &&
                long.TryParse(line.AsSpan(12), NumberStyles.Integer, CultureInfo.InvariantCulture, out var us) && us >= 0)
            {
                var percent = Math.Clamp(us / totalUs * 100, 0, 99);
                progress.Report(new TaskProgress(percent, string.Format(Strings.LocalCutProgress, (int)percent)));
            }
        }

        var result = await runner.RunAsync(ffmpeg, args, OnLine, ct);
        if (result.Success && File.Exists(output)) return output;

        log.Error($"Yerel kesim başarısız, çıkış kodu {result.ExitCode}.");
        throw new UserFacingException(Strings.LocalCutFailed);
    }

    public async Task ExtractPreviewAudioAsync(string source, string outputM4a, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var result = await runner.RunAsync(ffmpeg,
        [
            "-hide_banner", "-nostdin", "-nostats", "-y",
            "-i", source,
            "-vn", "-map", "0:a:0",
            "-c:a", "aac", "-b:a", "96k",
            outputM4a,
        ], null, ct);

        if (!result.Success || !File.Exists(outputM4a))
        {
            log.Error($"Önizleme sesi çıkarılamadı, çıkış kodu {result.ExitCode}.");
            throw new UserFacingException(Strings.PreviewAudioFailed);
        }
    }

    private static string Seconds(TimeSpan time) => time.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture);
}
