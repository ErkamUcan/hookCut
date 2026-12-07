using System.Globalization;
using System.Text;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Subtitles;

namespace Kesitci.Core.Media;

/// <param name="Subtitles">Videoya yakılacak altyazının ASS içeriği; null ise altyazısız.</param>
/// <param name="Layers">Çerçeve, logo, animasyon katmanları; null ise yok.</param>
/// <param name="Texts">Yazı katmanının ASS içeriği; null ise yazı yok.</param>
public sealed record RenderRequest(string Input, string Output, VideoInfo Source, int ForegroundHeight, int CropX,
    string? Subtitles = null, RenderLayers? Layers = null, string? Texts = null);

public interface IVerticalRenderService
{
    /// <summary>Bulanık arka planlı 9:16 video üretir. Çıktı dosyası varsa üzerine yazar (onay arayüzde alınır).</summary>
    Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Sonucun verilen andaki tek karesini png olarak üretir (aynı filtreyle; önizleme birebir sonuç gibi görünür).</summary>
    Task RenderFrameAsync(RenderRequest request, double atSeconds, string outputPng, CancellationToken ct);

    /// <summary>Oynatma önizlemesi: verilen andan başlayan kısa, küçük boyutlu, sesli bir klip (aynı filtreyle).</summary>
    Task RenderPreviewClipAsync(RenderRequest request, double fromSeconds, double seconds, string outputMp4, CancellationToken ct);

    /// <summary>
    /// Önizlemeler için kesitin düşük çözünürlüklü, sık anahtar kareli kopyasını üretir (proxy). Önizleme karesi ve oynatma
    /// bundan çok daha hızlı çizilir; son video her zaman asıl dosyadan üretilir.
    /// </summary>
    Task CreateProxyAsync(string input, string outputMp4, CancellationToken ct);
}

public sealed class VerticalRenderService(IToolLocator tools, ProcessRunner runner, IAppLog log) : IVerticalRenderService
{
    private const string RenderAssName = "altyazi.ass";
    private const string PreviewAssName = "onizleme.ass";
    private const string ClipAssName = "oynatma.ass";
    private const string RenderTextName = "yazi.ass";
    private const string PreviewTextName = "onizleme-yazi.ass";
    private const string ClipTextName = "oynatma-yazi.ass";

    /// <summary>Yalnızca bulanık arka plan + kadraj (katmansız, altyazısız) filtresi.</summary>
    public static string BuildFilter(int foregroundHeight, int cropX) =>
        RenderComposer.Build(foregroundHeight, cropX, RenderLayers.None, null).Filter;

    /// <summary>Altyazı (ya da yazı katmanı) varsa ass dosyasını ve yazı tiplerini çalışma klasörüne yazar; ffmpeg orada çalışır.</summary>
    private static string? PrepareSubtitles(string? subtitles, string assName)
    {
        if (subtitles is null) return null;
        Directory.CreateDirectory(AppPaths.RenderDir);
        FontStore.ExtractTo(AppPaths.RenderDir);
        File.WriteAllText(Path.Combine(AppPaths.RenderDir, assName), subtitles, new UTF8Encoding(false));
        return assName;
    }

    private static string Seconds(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    public async Task RenderFrameAsync(RenderRequest request, double atSeconds, string outputPng, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var assFile = PrepareSubtitles(request.Subtitles, PreviewAssName);
        var textFile = PrepareSubtitles(request.Texts, PreviewTextName);
        var graph = RenderComposer.Build(request.ForegroundHeight, request.CropX, request.Layers ?? RenderLayers.None, assFile,
            RenderComposer.PreviewScale, textFile);

        // -copyts: kare kendi zamanını korur; altyazı ve animasyon o anki hallerini gösterir.
        List<string> args = ["-hide_banner", "-nostdin", "-y", "-ss", Seconds(atSeconds), "-copyts", "-i", request.Input];
        args.AddRange(graph.ExtraInputs);
        args.AddRange(["-filter_complex", graph.Filter, "-map", RenderComposer.OutputLabel, "-frames:v", "1", "-update", "1", outputPng]);

        var result = await runner.RunAsync(ffmpeg, args, null, ct, workingDirectory: AppPaths.RenderDir.CreateAndReturn());
        if (!result.Success || !File.Exists(outputPng)) throw new UserFacingException(Strings.PreviewFailed);
    }

    public async Task RenderPreviewClipAsync(RenderRequest request, double fromSeconds, double seconds, string outputMp4, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var assFile = PrepareSubtitles(request.Subtitles, ClipAssName);
        var textFile = PrepareSubtitles(request.Texts, ClipTextName);
        var graph = RenderComposer.Build(request.ForegroundHeight, request.CropX, request.Layers ?? RenderLayers.None, assFile,
            RenderComposer.PreviewScale, textFile);

        List<string> args =
        [
            "-hide_banner", "-nostdin", "-y",
            "-ss", Seconds(fromSeconds), "-t", Seconds(seconds), "-copyts", "-i", request.Input,
        ];
        args.AddRange(graph.ExtraInputs);
        args.AddRange(
        [
            // Zaman damgaları sıfırdan başlasın ki oynatıcı baştan oynatsın.
            "-filter_complex", graph.Filter.Replace(RenderComposer.OutputLabel, ",setpts=PTS-STARTPTS" + RenderComposer.OutputLabel),
            "-map", RenderComposer.OutputLabel, "-map", "0:a?",
            "-af", (Transitions.AudioFilter(request.Layers?.Transitions) is { } fades ? fades + "," : "") + "asetpts=PTS-STARTPTS",
            "-t", Seconds(seconds),
            "-c:v", "libx264", "-preset", "ultrafast", "-crf", "28", "-c:a", "aac", "-b:a", "128k",
            outputMp4,
        ]);

        var result = await runner.RunAsync(ffmpeg, args, null, ct, workingDirectory: AppPaths.RenderDir.CreateAndReturn());
        if (!result.Success || !File.Exists(outputMp4)) throw new UserFacingException(Strings.PlaybackPreviewFailed);
    }

    public async Task CreateProxyAsync(string input, string outputMp4, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var temp = outputMp4 + ".yapiliyor.mp4";
        // 720 satır, önizlemenin 540x960 ön planı (en fazla ~960 satır) için yeterli; yarım saniyede bir anahtar kare
        // sayesinde istenen ana atlamak neredeyse anlık.
        string[] args =
        [
            "-hide_banner", "-nostdin", "-y", "-i", input,
            "-map", "0:v:0", "-map", "0:a?", "-vf", "scale=-2:'min(720,ih)'",
            "-c:v", "libx264", "-preset", "ultrafast", "-crf", "26", "-force_key_frames", "expr:gte(t,n_forced*0.5)",
            "-c:a", "aac", "-b:a", "96k", temp,
        ];
        try
        {
            var result = await runner.RunAsync(ffmpeg, args, null, ct);
            if (!result.Success || !File.Exists(temp)) throw new UserFacingException(Strings.PreviewFailed);
            File.Move(temp, outputMp4, overwrite: true);
        }
        finally
        {
            TryDelete(temp);
        }
    }

    public async Task RenderAsync(RenderRequest request, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var assFile = PrepareSubtitles(request.Subtitles, RenderAssName);
        var textFile = PrepareSubtitles(request.Texts, RenderTextName);
        var graph = RenderComposer.Build(request.ForegroundHeight, request.CropX, request.Layers ?? RenderLayers.None, assFile,
            textAssFile: textFile);

        // Önce geçici dosyaya yaz; yarım kalan bir çıktı asla asıl ad altında durmasın.
        var temp = Path.Combine(Path.GetDirectoryName(request.Output)!,
            Path.GetFileNameWithoutExtension(request.Output) + ".yapiliyor.mp4");

        List<string> args = ["-hide_banner", "-nostdin", "-nostats", "-y", "-i", request.Input];
        args.AddRange(graph.ExtraInputs);
        args.AddRange(
        [
            "-filter_complex", graph.Filter,
            "-map", RenderComposer.OutputLabel, "-map", "0:a?",
            "-c:v", "libx264", "-crf", "18", "-preset", "veryfast",
        ]);
        // Giriş/çıkışta ses de yumuşar; bunun için ses yeniden kodlanır (yoksa olduğu gibi kopyalanır).
        if (Transitions.AudioFilter(request.Layers?.Transitions) is { } audioFades)
            args.AddRange(["-af", audioFades, "-c:a", "aac", "-b:a", "192k"]);
        else
            args.AddRange(["-c:a", "copy"]);
        args.AddRange(
        [
            "-progress", "pipe:1",
            temp,
        ]);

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
            var result = await runner.RunAsync(ffmpeg, args, OnLine, ct, workingDirectory: AppPaths.RenderDir.CreateAndReturn());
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

internal static class DirectoryExtensions
{
    public static string CreateAndReturn(this string directory)
    {
        Directory.CreateDirectory(directory);
        return directory;
    }
}
