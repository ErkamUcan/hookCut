using System.Globalization;
using System.Text.Json;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public sealed record VideoInfo(int Width, int Height, TimeSpan Duration);

public interface IMediaProbe
{
    Task<VideoInfo> ProbeAsync(string file, CancellationToken ct);

    /// <summary>Videodan tek bir kareyi png olarak çıkarır.</summary>
    Task ExtractFrameAsync(string file, TimeSpan at, string outputPng, CancellationToken ct);
}

public sealed class MediaProbe(IToolLocator tools, ProcessRunner runner) : IMediaProbe
{
    public async Task<VideoInfo> ProbeAsync(string file, CancellationToken ct)
    {
        var ffprobe = tools.Require(Tool.Ffprobe);
        var output = new System.Text.StringBuilder();
        var result = await runner.RunAsync(ffprobe,
        [
            "-v", "error",
            "-select_streams", "v:0",
            "-show_entries", "stream=width,height:format=duration",
            "-of", "json",
            file,
        ], line => output.AppendLine(line), ct);

        if (!result.Success) throw new UserFacingException(Strings.ProbeFailed);

        try
        {
            using var json = JsonDocument.Parse(output.ToString());
            var stream = json.RootElement.GetProperty("streams")[0];
            var duration = double.Parse(json.RootElement.GetProperty("format").GetProperty("duration").GetString()!,
                CultureInfo.InvariantCulture);
            return new VideoInfo(stream.GetProperty("width").GetInt32(), stream.GetProperty("height").GetInt32(),
                TimeSpan.FromSeconds(duration));
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IndexOutOfRangeException or FormatException
                                       or InvalidOperationException or ArgumentNullException)
        {
            throw new UserFacingException(Strings.ProbeFailed, ex);
        }
    }

    public async Task ExtractFrameAsync(string file, TimeSpan at, string outputPng, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        var result = await runner.RunAsync(ffmpeg,
        [
            "-hide_banner", "-nostdin", "-y",
            "-ss", at.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture),
            "-i", file,
            "-frames:v", "1",
            outputPng,
        ], null, ct);

        if (!result.Success || !File.Exists(outputPng)) throw new UserFacingException(Strings.PreviewFailed);
    }
}
