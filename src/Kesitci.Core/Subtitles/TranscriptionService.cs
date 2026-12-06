using System.Text;
using System.Text.Json;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;

namespace Kesitci.Core.Subtitles;

public interface ITranscriptionService
{
    bool IsModelInstalled { get; }
    int ModelSizeMb { get; }

    Task InstallModelAsync(IProgress<TaskProgress> progress, CancellationToken ct);

    /// <summary>Videonun konuşmasını yazıya döker; düzeltmeleri uygular ve satırlara böler.</summary>
    /// <param name="language">"tr", "ar", "en" ya da "auto".</param>
    Task<SubtitleDocument> TranscribeAsync(string video, string language, IProgress<TaskProgress> progress, CancellationToken ct);
}

/// <param name="selfExe">Yazıya dökme işlemini başlatacak exe (uygulamanın kendisi; bkz. <see cref="WhisperCli"/>).</param>
public sealed class TranscriptionService(IToolLocator tools, ProcessRunner runner, SubtitleTerms terms, IAppLog log, string selfExe)
    : ITranscriptionService
{
    public const string ModelFileName = "ggml-large-v3-turbo-q5_0.bin";
    private const string ModelUrl = "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/" + ModelFileName;
    private const long ModelBytes = 574_041_195;

    public static string ModelPath => Path.Combine(AppPaths.ModelsDir, ModelFileName);

    // Yarım inmiş ya da bozuk dosya kurulu sayılmasın.
    public bool IsModelInstalled => File.Exists(ModelPath) && new FileInfo(ModelPath).Length == ModelBytes;

    public int ModelSizeMb => (int)(ModelBytes / 1_000_000);

    public async Task InstallModelAsync(IProgress<TaskProgress> progress, CancellationToken ct)
    {
        Directory.CreateDirectory(AppPaths.ModelsDir);
        var temp = ModelPath + ".indiriliyor";
        log.Info("Model indiriliyor: " + ModelUrl);
        progress.Report(new TaskProgress(0, string.Format(Strings.ModelDownloading, 0)));
        try
        {
            await HttpDownload.ToFileAsync(ModelUrl, temp,
                percent => progress.Report(new TaskProgress(percent, string.Format(Strings.ModelDownloading, percent))), ct);
            if (new FileInfo(temp).Length != ModelBytes) throw new IOException("Model dosyasının boyutu beklenenden farklı.");
            File.Move(temp, ModelPath, overwrite: true);
            log.Info("Model kuruldu: " + ModelPath);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException or TaskCanceledException
                                       && !ct.IsCancellationRequested)
        {
            log.Error("Model indirilemedi.", ex);
            throw new UserFacingException(Strings.ModelDownloadFailed, ex);
        }
        finally
        {
            TryDelete(temp);
        }
    }

    public async Task<SubtitleDocument> TranscribeAsync(string video, string language, IProgress<TaskProgress> progress, CancellationToken ct)
    {
        var ffmpeg = tools.Require(Tool.Ffmpeg);
        Directory.CreateDirectory(AppPaths.TempDir);
        var id = Guid.NewGuid().ToString("N");
        var wav = Path.Combine(AppPaths.TempDir, id + ".wav");
        var promptFile = Path.Combine(AppPaths.TempDir, id + "-ipucu.txt");
        var output = Path.Combine(AppPaths.TempDir, id + "-kelimeler.json");

        try
        {
            progress.Report(new TaskProgress(null, Strings.TranscribePreparing));
            var extract = await runner.RunAsync(ffmpeg,
                ["-hide_banner", "-nostdin", "-y", "-i", video, "-vn", "-ar", "16000", "-ac", "1", "-c:a", "pcm_s16le", wav], null, ct);
            if (!extract.Success || !File.Exists(wav)) throw new UserFacingException(Strings.TranscribeFailed);

            // Terim listesi Türkçe; başka dilde ipucu yanlış alfabeye çekebilir.
            var prompt = language is "tr" or WhisperCli.AutoLanguage ? SubtitleTerms.BuildPrompt(terms.LoadTerms()) : "";
            await File.WriteAllTextAsync(promptFile, prompt, new UTF8Encoding(false), ct);

            // Önce ekran kartıyla (varsa), olmazsa yalnızca işlemciyle.
            if (!await RunWhisperAsync(wav, promptFile, output, language, cpuOnly: false, progress, ct))
            {
                log.Info("Yazıya dökme ekran kartıyla başarısız oldu, işlemciyle yeniden deneniyor.");
                if (!await RunWhisperAsync(wav, promptFile, output, language, cpuOnly: true, progress, ct))
                    throw new UserFacingException(Strings.TranscribeFailed);
            }

            var words = JsonSerializer.Deserialize<List<SubtitleWord>>(await File.ReadAllTextAsync(output, ct)) ?? [];
            if (words.Count == 0) throw new UserFacingException(Strings.TranscribeNoSpeech);

            words = WordTiming.TrimLeadingSilence(words, await DetectSilencesAsync(ffmpeg, wav, ct));

            words = TextCorrections.Apply(words, terms.LoadCorrections());
            log.Info($"Yazıya döküldü: {words.Count} kelime.");
            return new SubtitleDocument { Lines = WordGrouper.Group(words) };
        }
        catch (JsonException ex)
        {
            log.Error("Yazıya dökme sonucu okunamadı.", ex);
            throw new UserFacingException(Strings.TranscribeFailed, ex);
        }
        finally
        {
            TryDelete(wav);
            TryDelete(promptFile);
            TryDelete(output);
        }
    }

    private async Task<List<Silence>> DetectSilencesAsync(string ffmpeg, string wav, CancellationToken ct)
    {
        var lines = new List<string>();
        var result = await runner.RunAsync(ffmpeg,
            ["-hide_banner", "-nostdin", "-nostats", "-i", wav, "-af", WordTiming.SilenceFilter, "-f", "null", "-"],
            line => { lock (lines) lines.Add(line); }, ct);
        if (!result.Success) return [];
        lock (lines) return WordTiming.ParseSilences(lines);
    }

    private async Task<bool> RunWhisperAsync(string wav, string promptFile, string output, string language, bool cpuOnly,
        IProgress<TaskProgress> progress, CancellationToken ct)
    {
        List<string> args = [WhisperCli.Command, wav, ModelPath, promptFile, output, WhisperCli.LanguageFlag, language];
        if (cpuOnly) args.Add(WhisperCli.CpuFlag);

        progress.Report(new TaskProgress(0, string.Format(Strings.Transcribing, 0)));
        void OnLine(string line)
        {
            if (line.StartsWith(WhisperCli.ProgressPrefix, StringComparison.Ordinal) &&
                int.TryParse(line.AsSpan(WhisperCli.ProgressPrefix.Length), out var percent))
            {
                percent = Math.Clamp(percent, 0, 99);
                progress.Report(new TaskProgress(percent, string.Format(Strings.Transcribing, percent)));
            }
        }

        var result = await runner.RunAsync(selfExe, args, OnLine, ct);
        return result.Success && File.Exists(output);
    }

    private void TryDelete(string file)
    {
        try { if (File.Exists(file)) File.Delete(file); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Geçici dosya silinemedi: " + file, ex);
        }
    }
}
