using System.Globalization;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Subtitles;

namespace Kesitci.Core.Media;

/// <param name="Subtitles">Videoya yakılacak altyazının ASS içeriği; null ise altyazısız.</param>
public sealed record RenderRequest(string Input, string Output, VideoInfo Source, int ForegroundHeight, int CropX, string? Subtitles = null);

public interface IVerticalRenderService
{
    /// <summary>Bulanık arka planlı 9:16 video üretir. Çıktı dosyası varsa üzerine yazar (onay arayüzde alınır).</summary>
    Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Sonucun verilen andaki tek karesini png olarak üretir (aynı filtreyle; önizleme birebir sonuç gibi görünür).</summary>
    Task RenderFrameAsync(RenderRequest request, double atSeconds, string outputPng, CancellationToken ct);
}

public sealed class VerticalRenderService(IToolLocator tools, ProcessRunner runner, IAppLog log) : IVerticalRenderService
{
    private const string RenderAssName = "altyazi.ass";
    private const string PreviewAssName = "onizleme.ass";

    /// <param name="assFile">Altyazı dosyasının çalışma klasörüne göre adı; null ise altyazısız.</param>
    public static string BuildFilter(int foregroundHeight, int cropX, string? assFile = null) =>
        "[0:v]split[a][b];" +
        $"[a]scale={CropMath.OutputWidth}:{CropMath.OutputHeight}:force_original_aspect_ratio=increase," +
        $"crop={CropMath.OutputWidth}:{CropMath.OutputHeight},boxblur=25:2[bg];" +
        $"[b]scale=-2:{foregroundHeight},crop={CropMath.OutputWidth}:{foregroundHeight}:{cropX}:0[fg];" +
        "[bg][fg]overlay=0:(H-h)/2" +
        (assFile is null ? "" : $",ass={assFile}:fontsdir={FontStore.DirName}");

    /// <summary>Altyazı varsa ass dosyasını ve yazı tiplerini çalışma klasörüne yazar; ffmpeg orada çalışır.</summary>
    private static string? PrepareSubtitles(string? subtitles, string assName)
    {
        if (subtitles is null) return null;
        Directory.CreateDirectory(AppPaths.RenderDir);
        FontStore.ExtractTo(AppPaths.RenderDir);
        File.WriteAllText(Path.Combine(AppPaths.RenderDir, assName), subtitles, new System.Text.UTF8Encoding(false));
        return assName;
    }

    public async Task RenderFrameAsync(RenderRequest request, double atSeconds, string outputPng, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var assFile = PrepareSubtitles(request.Subtitles, PreviewAssName);
        var result = await runner.RunAsync(ffmpeg,
        [
            "-hide_banner", "-nostdin", "-y",
            // -copyts: kare kendi zamanını korur, altyazı o anki satırı gösterir.
            "-ss", atSeconds.ToString("0.###", CultureInfo.InvariantCulture), "-copyts",
            "-i", request.Input,
            "-filter_complex", BuildFilter(request.ForegroundHeight, request.CropX, assFile),
            "-frames:v", "1", "-update", "1",
            outputPng,
        ], null, ct, workingDirectory: assFile is null ? null : AppPaths.RenderDir);

        if (!result.Success || !File.Exists(outputPng)) throw new UserFacingException(Strings.PreviewFailed);
    }

    public async Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var assFile = PrepareSubtitles(request.Subtitles, RenderAssName);

        // Önce geçici dosyaya yaz; yarım kalan bir çıktı asla asıl ad altında durmasın.
        var temp = Path.Combine(Path.GetDirectoryName(request.Output)!,
            Path.GetFileNameWithoutExtension(request.Output) + ".yapiliyor.mp4");

        var args = new List<string>
        {
            "-hide_banner", "-nostdin", "-nostats", "-y",
            "-i", request.Input,
            "-filter_complex", BuildFilter(request.ForegroundHeight, request.CropX, assFile),
            "-c:v", "libx264", "-crf", "18", "-preset", "veryfast",
            "-c:a", "copy",
            "-progress", "pipe:1",
            temp,
        };

        var totalUs = Math.Max(1, request.Source.Duration.TotalMicroseconds);
        progress.Report(new TaskProgress(0, string.Format(Strings.RenderProgress, 0)));

        void OnLine(string line)
        {
            if (line.StartsWith("out_time_us=", StringComparison.Ordinal) &&
                long.TryParse(line.AsSpan(12), NumberStyles.Integer, CultureInfo.InvariantCulture, out var us) && us >= 0)
            {
                var percent = Math.Clamp(us / totalUs * 100, 0, 99);
                progress.Report(new TaskProgress(percent, string.Format(Strings.RenderProgress, (int)percent)));
            }
        }

        try
        {
            var result = await runner.RunAsync(ffmpeg, args, OnLine, ct, workingDirectory: assFile is null ? null : AppPaths.RenderDir);
            if (!result.Success || !File.Exists(temp))
            {
                log.Error($"Dikey video oluşturulamadı, çıkış kodu {result.ExitCode}.");
                throw new UserFacingException(Strings.RenderFailed);
            }

            File.Move(temp, request.Output, overwrite: true);
        }
        finally
        {
            TryDelete(temp);
        }
    }

    private void TryDelete(string file)
    {
        try { if (File.Exists(file)) File.Delete(file); }
        catch (IOException ex) { log.Error("Geçici dosya silinemedi: " + file, ex); }
        catch (UnauthorizedAccessException ex) { log.Error("Geçici dosya silinemedi: " + file, ex); }
    }
}
