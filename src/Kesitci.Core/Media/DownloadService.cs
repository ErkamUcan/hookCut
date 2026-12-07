using System.Globalization;
using System.Text.RegularExpressions;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public sealed record DownloadRequest(string Url, TimeSpan Start, TimeSpan End, string Folder, string FileBaseName);

public interface IDownloadService
{
    /// <summary>Kesiti indirir ve oluşan mp4'ün tam yolunu döndürür.</summary>
    Task<string> DownloadAsync(DownloadRequest request, IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Önizleme için videonun yalnızca sesini (m4a) indirir; yüzde ilerlemesi bildirir.</summary>
    Task<string> DownloadPreviewAudioAsync(string url, string outputBasePath, IProgress<double> progress, CancellationToken ct);

    /// <summary>
    /// Videonun kanalın yüklediği altyazısını (ya da <paramref name="automatic"/> ise YouTube'un otomatik altyazısını)
    /// indirir. Bu dilde altyazı yoksa null.
    /// </summary>
    Task<string?> DownloadSubtitlesAsync(string url, string language, string outputBasePath, bool automatic, CancellationToken ct);
}

public sealed partial class DownloadService(IToolLocator tools, ProcessRunner runner, IAppLog log) : IDownloadService
{
    public async Task<string> DownloadAsync(DownloadRequest request, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ytDlp = tools.Require(Tool.YtDlp);
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var deno = tools.Require(Tool.Deno);

        var startSec = (int)request.Start.TotalSeconds;
        var endSec = (int)request.End.TotalSeconds;
        var duration = Math.Max(1, endSec - startSec);

        // yt-dlp çıktı şablonunda % özel karakterdir; klasör yolunda geçerse kaçırılmalı.
        var outputTemplate = Path.Combine(request.Folder, request.FileBaseName).Replace("%", "%%") + ".%(ext)s";

        var args = new List<string>
        {
            "--ignore-config",
            "--no-playlist",
            "-f", "bv*+ba/b",
            "--merge-output-format", "mp4",
            "--download-sections", $"*{startSec}-{endSec}",
            "--force-keyframes-at-cuts",
            "--ffmpeg-location", ffmpeg,
            "--newline",
            "--progress-template", "download:%(progress._percent_str)s",
            "-o", outputTemplate,
            request.Url,
        };

        progress.Report(new TaskProgress(null, Strings.DownloadPreparing));

        void OnLine(string line)
        {
            var percent = ParsePercent(line, duration);
            if (percent is { } p)
                progress.Report(new TaskProgress(p, string.Format(Strings.DownloadProgress, (int)p)));
        }

        var result = await runner.RunAsync(ytDlp, args, OnLine, ct, environment: YtDlpEnvironment(deno));

        var file = Path.Combine(request.Folder, request.FileBaseName + ".mp4");
        if (result.Success && File.Exists(file)) return file;

        log.Error($"İndirme başarısız. Çıkış kodu {result.ExitCode}, dosya var mı: {File.Exists(file)}");
        throw new UserFacingException(ExplainFailure(result.Output));
    }

    public async Task<string> DownloadPreviewAudioAsync(string url, string outputBasePath, IProgress<double> progress, CancellationToken ct)
    {
        var ytDlp = tools.Require(Tool.YtDlp);
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var deno = tools.Require(Tool.Deno);

        var args = new List<string>
        {
            "--ignore-config",
            "--no-playlist",
            "-f", "ba[ext=m4a]/ba[acodec^=mp4a]",
            "-N", "4",
            "--ffmpeg-location", ffmpeg,
            "--newline",
            "--progress-template", "download:%(progress._percent_str)s",
            "-o", outputBasePath.Replace("%", "%%") + ".%(ext)s",
            url,
        };

        void OnLine(string line)
        {
            var match = PercentRegex().Match(line);
            if (match.Success) progress.Report(double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));
        }

        var result = await runner.RunAsync(ytDlp, args, OnLine, ct, environment: YtDlpEnvironment(deno));
        var file = outputBasePath + ".m4a";
        if (result.Success && File.Exists(file)) return file;

        log.Error($"Önizleme sesi indirilemedi. Çıkış kodu {result.ExitCode}.");
        throw new UserFacingException(Strings.PreviewAudioFailed);
    }

    public async Task<string?> DownloadSubtitlesAsync(string url, string language, string outputBasePath, bool automatic, CancellationToken ct)
    {
        var ytDlp = tools.Require(Tool.YtDlp);
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var deno = tools.Require(Tool.Deno);

        // Önce kanalın yüklediği altyazı denenir; otomatik altyazı yalnızca kullanıcı onaylarsa (dini terimlerde zayıf).
        // Otomatikte videonun kendi dilindeki iz ("tr-orig") istenir: düz dil kodu YouTube'un çevirisini ister ve çoğu
        // zaman "429 Too Many Requests" ile reddedilir. Önce konuşma diline uyan iz, yoksa herhangi bir orijinal iz.
        string[] attempts = automatic ? [$"{language}-orig", ".*-orig"] : [$"{language},{language}-.*"];
        var dir = Path.GetDirectoryName(outputBasePath)!;
        var prefix = Path.GetFileName(outputBasePath) + ".";

        foreach (var langs in attempts)
        {
            var args = new List<string>
            {
                "--ignore-config",
                "--no-playlist",
                "--skip-download",
                // Altyazı küçük bir dosya: YouTube yavaşlatırsa dakikalarca yeniden denemek yerine kısa sürede vazgeç.
                "--retries", "2",
                "--socket-timeout", "15",
                automatic ? "--write-auto-subs" : "--write-subs",
                "--sub-langs", langs,
                "--sub-format", "vtt/srt/best",
                "--ffmpeg-location", ffmpeg,
                "-o", outputBasePath.Replace("%", "%%") + ".%(ext)s",
                url,
            };

            var result = await runner.RunAsync(ytDlp, args, null, ct, environment: YtDlpEnvironment(deno));
            var files = Directory.Exists(dir)
                ? Directory.GetFiles(dir, prefix + "*").Where(f => Subtitles.SubtitleImport.Extensions.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList()
                : [];
            // Birden çok iz inerse (ör. seslendirme varsa "tr-orig" ve "en-orig") konuşma diline uyan seçilir.
            var file = files.FirstOrDefault(f => Path.GetFileName(f).Contains("." + language + "-orig.", StringComparison.OrdinalIgnoreCase))
                       ?? files.FirstOrDefault();
            foreach (var other in files.Where(f => f != file))
            {
                try { File.Delete(other); }
                catch (IOException) { }
            }
            if (file is not null) return file;
            if (!result.Success)
            {
                log.Error($"Altyazı indirilemedi. Çıkış kodu {result.ExitCode}.");
                throw new UserFacingException(ExplainFailure(result.Output));
            }
            // Video açıldı ama bu dilde altyazı yok: varsa sonraki deneme.
        }
        return null;
    }

    /// <summary>yt-dlp, YouTube için deno'yu PATH'te arar.</summary>
    private static Dictionary<string, string?> YtDlpEnvironment(string deno) => new()
    {
        ["PATH"] = Path.GetDirectoryName(deno) + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH"),
        ["PYTHONIOENCODING"] = "utf-8",
        ["PYTHONUTF8"] = "1",
    };

    /// <summary>ffmpeg'in "time=00:00:12.34" satırlarından ya da yt-dlp'nin "42.3%" satırlarından yüzde çıkarır.</summary>
    public static double? ParsePercent(string line, double durationSeconds)
    {
        var time = FfmpegTimeRegex().Match(line);
        if (time.Success)
        {
            var seconds = int.Parse(time.Groups[1].Value) * 3600 + int.Parse(time.Groups[2].Value) * 60 +
                          double.Parse(time.Groups[3].Value, CultureInfo.InvariantCulture);
            return Math.Clamp(seconds / durationSeconds * 100, 0, 99);
        }

        var percent = PercentRegex().Match(line);
        if (percent.Success)
            return Math.Clamp(double.Parse(percent.Groups[1].Value, CultureInfo.InvariantCulture), 0, 100);

        return null;
    }

    private static string ExplainFailure(string output)
    {
        bool Has(string s) => output.Contains(s, StringComparison.OrdinalIgnoreCase);

        if (Has("Video unavailable") || Has("video is unavailable") || Has("Private video") || Has("This video is private") || Has("has been removed"))
            return Strings.DownloadUnavailable;
        if (Has("Sign in to confirm") || Has("HTTP Error 403") || Has("HTTP Error 429"))
            return Strings.DownloadBlocked;
        if (Has("getaddrinfo") || Has("Failed to resolve") || Has("Unable to download webpage") || Has("timed out") ||
            Has("No connection could be made") || Has("Connection reset"))
            return Strings.DownloadNoInternet;
        return Strings.DownloadFailed;
    }

    [GeneratedRegex(@"time=(\d+):(\d{2}):(\d{2}(?:\.\d+)?)")]
    private static partial Regex FfmpegTimeRegex();

    [GeneratedRegex(@"^\s*(\d{1,3}(?:\.\d+)?)%\s*$")]
    private static partial Regex PercentRegex();
}
