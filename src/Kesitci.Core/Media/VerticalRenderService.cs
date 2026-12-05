using System.Globalization;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public sealed record RenderRequest(string Input, string Output, VideoInfo Source, int ForegroundHeight, int CropX);

public interface IVerticalRenderService
{
    /// <summary>Bulanık arka planlı 9:16 video üretir. Çıktı dosyası varsa üzerine yazar (onay arayüzde alınır).</summary>
    Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct);
}

public sealed class VerticalRenderService(IToolLocator tools, ProcessRunner runner, IAppLog log) : IVerticalRenderService
{
    public static string BuildFilter(int foregroundHeight, int cropX) =>
        "[0:v]split[a][b];" +
        $"[a]scale={CropMath.OutputWidth}:{CropMath.OutputHeight}:force_original_aspect_ratio=increase," +
        $"crop={CropMath.OutputWidth}:{CropMath.OutputHeight},boxblur=25:2[bg];" +
        $"[b]scale=-2:{foregroundHeight},crop={CropMath.OutputWidth}:{foregroundHeight}:{cropX}:0[fg];" +
        "[bg][fg]overlay=0:(H-h)/2";

    public async Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);

        // Önce geçici dosyaya yaz; yarım kalan bir çıktı asla asıl ad altında durmasın.
        var temp = Path.Combine(Path.GetDirectoryName(request.Output)!,
            Path.GetFileNameWithoutExtension(request.Output) + ".yapiliyor.mp4");

        var args = new List<string>
        {
            "-hide_banner", "-nostdin", "-nostats", "-y",
            "-i", request.Input,
            "-filter_complex", BuildFilter(request.ForegroundHeight, request.CropX),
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
            var result = await runner.RunAsync(ffmpeg, args, OnLine, ct);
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
