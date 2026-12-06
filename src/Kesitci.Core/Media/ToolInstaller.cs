using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public interface IToolInstaller
{
    /// <summary>Verilen araçları resmi kaynaklarından %LOCALAPPDATA%\Kesitci\tools klasörüne indirir (varsa yenisiyle değiştirir).</summary>
    Task InstallAsync(IReadOnlyCollection<Tool> tools, IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Kullanıcıya gösterilecek yaklaşık indirme boyutu (MB).</summary>
    int ApproximateSizeMb(IReadOnlyCollection<Tool> tools);
}

public sealed partial class ToolInstaller(IAppLog log) : IToolInstaller
{
    private const string YtDlpUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";
    private const string DenoUrl = "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip";
    private const string FfmpegReleaseApi = "https://api.github.com/repos/BtbN/FFmpeg-Builds/releases/latest";
    private const string FfmpegFallbackUrl =
        "https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip";

    private static readonly HttpClient Http = CreateClient();

    /// <summary>ffmpeg ve ffprobe aynı paketten gelir; her paket bir kez indirilir.</summary>
    private enum Package { YtDlp, Ffmpeg, Deno }

    private static Package PackageOf(Tool tool) => tool switch
    {
        Tool.YtDlp => Package.YtDlp,
        Tool.Ffmpeg or Tool.Ffprobe => Package.Ffmpeg,
        Tool.Deno => Package.Deno,
        _ => throw new ArgumentOutOfRangeException(nameof(tool)),
    };

    private static string PackageName(Package p) => p switch
    {
        Package.YtDlp => "yt-dlp",
        Package.Ffmpeg => "ffmpeg",
        _ => "deno",
    };

    private static int PackageSizeMb(Package p) => p switch
    {
        Package.YtDlp => 25,
        Package.Ffmpeg => 200,
        _ => 45,
    };

    public int ApproximateSizeMb(IReadOnlyCollection<Tool> tools) => tools.Select(PackageOf).Distinct().Sum(PackageSizeMb);

    public async Task InstallAsync(IReadOnlyCollection<Tool> tools, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var packages = tools.Select(PackageOf).Distinct().Order().ToList();
        Directory.CreateDirectory(AppPaths.ToolsDir);
        Directory.CreateDirectory(AppPaths.TempDir);

        for (var i = 0; i < packages.Count; i++)
        {
            var package = packages[i];
            var label = string.Format(Strings.ToolDownloadProgress, PackageName(package), "{0}", i + 1, packages.Count);
            var temp = Path.Combine(AppPaths.TempDir, $"{PackageName(package)}-{Guid.NewGuid():N}.indiriliyor");
            try
            {
                var url = package switch
                {
                    Package.YtDlp => YtDlpUrl,
                    Package.Deno => DenoUrl,
                    _ => await FindFfmpegUrlAsync(ct),
                };

                await DownloadAsync(url, temp, label, progress, ct);
                progress.Report(new TaskProgress(null, string.Format(Strings.ToolInstalling, PackageName(package))));

                switch (package)
                {
                    case Package.YtDlp:
                        Replace(temp, ToolLocator.ExeName(Tool.YtDlp));
                        break;
                    case Package.Deno:
                        ExtractFromZip(temp, ("deno.exe", ToolLocator.ExeName(Tool.Deno)));
                        break;
                    default:
                        ExtractFromZip(temp, ("/bin/ffmpeg.exe", ToolLocator.ExeName(Tool.Ffmpeg)),
                            ("/bin/ffprobe.exe", ToolLocator.ExeName(Tool.Ffprobe)));
                        break;
                }

                log.Info($"{PackageName(package)} kuruldu: {AppPaths.ToolsDir}");
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException or UnauthorizedAccessException
                                           or TaskCanceledException && !ct.IsCancellationRequested)
            {
                log.Error($"{PackageName(package)} kurulamadı.", ex);
                throw new UserFacingException(string.Format(Strings.ToolInstallFailed, PackageName(package)), ex);
            }
            finally
            {
                TryDelete(temp);
            }
        }
    }

    /// <summary>BtbN'in en yeni kararlı sürüm dalını (ör. n9.1) seçer; bulunamazsa master derlemesine düşer.</summary>
    private async Task<string> FindFfmpegUrlAsync(CancellationToken ct)
    {
        try
        {
            using var json = JsonDocument.Parse(await Http.GetStringAsync(FfmpegReleaseApi, ct));
            var best = json.RootElement.GetProperty("assets").EnumerateArray()
                .Select(a => (Name: a.GetProperty("name").GetString() ?? "", Url: a.GetProperty("browser_download_url").GetString() ?? ""))
                .Select(a => (a.Url, Match: FfmpegStableRegex().Match(a.Name)))
                .Where(a => a.Match.Success)
                .OrderByDescending(a => int.Parse(a.Match.Groups[1].Value))
                .ThenByDescending(a => int.Parse(a.Match.Groups[2].Value))
                .Select(a => a.Url)
                .FirstOrDefault();
            if (best is not null) return best;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException
                                       or TaskCanceledException && !ct.IsCancellationRequested)
        {
            log.Error("ffmpeg sürüm listesi alınamadı, master derlemesi kullanılacak.", ex);
        }
        return FfmpegFallbackUrl;
    }

    private async Task DownloadAsync(string url, string target, string label, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        log.Info($"İndiriliyor: {url}");
        using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        var total = response.Content.Headers.ContentLength;
        await using var source = await response.Content.ReadAsStreamAsync(ct);
        await using var file = File.Create(target);

        var buffer = new byte[81920];
        long done = 0;
        var lastPercent = -1;
        int read;
        while ((read = await source.ReadAsync(buffer, ct)) > 0)
        {
            await file.WriteAsync(buffer.AsMemory(0, read), ct);
            done += read;
            if (total is > 0)
            {
                var percent = (int)(done * 100 / total.Value);
                if (percent != lastPercent)
                {
                    lastPercent = percent;
                    progress.Report(new TaskProgress(percent, string.Format(label, percent)));
                }
            }
        }

        if (total is > 0 && done != total) throw new IOException($"Eksik indirme: {done}/{total} bayt.");
    }

    private static void ExtractFromZip(string zipPath, params (string EntrySuffix, string ExeName)[] files)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        foreach (var (suffix, exeName) in files)
        {
            var entry = zip.Entries.FirstOrDefault(e => ("/" + e.FullName.Replace('\\', '/')).EndsWith("/" + suffix.TrimStart('/'),
                            StringComparison.OrdinalIgnoreCase))
                        ?? throw new InvalidDataException($"{suffix} paket içinde bulunamadı.");
            var temp = Path.Combine(AppPaths.ToolsDir, exeName + ".yeni");
            entry.ExtractToFile(temp, overwrite: true);
            Replace(temp, exeName);
        }
    }

    /// <summary>İndirilen dosyayı araç klasörüne taşır; eski sürüm varsa yerine geçer.</summary>
    private static void Replace(string source, string exeName) =>
        File.Move(source, Path.Combine(AppPaths.ToolsDir, exeName), overwrite: true);

    private void TryDelete(string file)
    {
        try { if (File.Exists(file)) File.Delete(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Geçici dosya silinemedi: " + file, ex);
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Kesitci/1.0");
        return client;
    }

    // ffmpeg-n9.1-latest-win64-gpl-9.1.zip
    [GeneratedRegex(@"^ffmpeg-n(\d+)\.(\d+)-latest-win64-gpl-\d+\.\d+\.zip$")]
    private static partial Regex FfmpegStableRegex();
}
