using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public enum Tool { YtDlp, Ffmpeg, Ffprobe, Deno }

public interface IToolLocator
{
    /// <summary>Aracın tam yolu; bulunamazsa null.</summary>
    string? Find(Tool tool);

    /// <summary>Bulunamazsa anlaşılır bir hata fırlatır.</summary>
    string Require(Tool tool);

    IReadOnlyList<Tool> FindMissing();
}

/// <summary>Araçları önce %LOCALAPPDATA%\Kesitci\tools içinde, sonra PATH'te arar.</summary>
public sealed class ToolLocator(IAppLog log) : IToolLocator
{
    public static string ExeName(Tool tool) => tool switch
    {
        Tool.YtDlp => "yt-dlp.exe",
        Tool.Ffmpeg => "ffmpeg.exe",
        Tool.Ffprobe => "ffprobe.exe",
        Tool.Deno => "deno.exe",
        _ => throw new ArgumentOutOfRangeException(nameof(tool)),
    };

    public static string MissingMessage(Tool tool) => tool switch
    {
        Tool.YtDlp => Strings.ToolYtDlpMissing,
        Tool.Ffmpeg => Strings.ToolFfmpegMissing,
        Tool.Ffprobe => Strings.ToolFfprobeMissing,
        Tool.Deno => Strings.ToolDenoMissing,
        _ => throw new ArgumentOutOfRangeException(nameof(tool)),
    };

    public string? Find(Tool tool)
    {
        var exe = ExeName(tool);

        var local = Path.Combine(AppPaths.ToolsDir, exe);
        if (File.Exists(local)) return local;

        var pathVar = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in pathVar.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(dir.Trim().Trim('"'), exe);
                if (File.Exists(candidate)) return candidate;
            }
            catch (ArgumentException) { /* PATH'te bozuk girdi */ }
        }

        return null;
    }

    public string Require(Tool tool)
    {
        var path = Find(tool);
        if (path is not null) return path;
        log.Error($"{ExeName(tool)} bulunamadı.");
        throw new UserFacingException(MissingMessage(tool));
    }

    public IReadOnlyList<Tool> FindMissing()
    {
        var missing = Enum.GetValues<Tool>().Where(t => Find(t) is null).ToList();
        log.Info(missing.Count == 0
            ? "Araç kontrolü: hepsi bulundu. " + string.Join(", ", Enum.GetValues<Tool>().Select(t => $"{t}={Find(t)}"))
            : "Araç kontrolü: eksik → " + string.Join(", ", missing));
        return missing;
    }
}
