using System.Text;
using System.Text.Json;
using Whisper.net;
using Whisper.net.LibraryLoader;

namespace Kesitci.Core.Subtitles;

/// <summary>
/// Yazıya dökmeyi ayrı bir işlemde çalıştırır:
/// Kesitci.exe --yaziya-dok &lt;wav&gt; &lt;model&gt; &lt;ipucu.txt&gt; &lt;cikti.json&gt; [--dil tr|ar|en|auto] [--cpu]
/// Yerel (native) Whisper kodu ya da ekran kartı sürücüsü çökerse ana uygulama etkilenmez; ana uygulama işlemciyle yeniden dener.
/// Çıktı: stdout'a "progress:NN" satırları, sonuçta kelimelerin JSON listesi.
/// </summary>
public static class WhisperCli
{
    public const string Command = "--yaziya-dok";
    public const string CpuFlag = "--cpu";
    public const string LanguageFlag = "--dil";
    public const string AutoLanguage = "auto";
    public const string ProgressPrefix = "progress:";
    public const string RuntimePrefix = "runtime:";

    public static async Task<int> RunAsync(string[] args)
    {
        try
        {
            if (args.Length < 5 || args[0] != Command)
            {
                Console.Error.WriteLine("Kullanım: --yaziya-dok <wav> <model> <ipucu.txt> <cikti.json> [--cpu]");
                return 64;
            }

            var (wav, model, promptFile, output) = (args[1], args[2], args[3], args[4]);
            if (args.Contains(CpuFlag)) RuntimeOptions.RuntimeLibraryOrder = [RuntimeLibrary.Cpu, RuntimeLibrary.CpuNoAvx];

            var languageIndex = Array.IndexOf(args, LanguageFlag);
            var language = languageIndex > 0 && languageIndex + 1 < args.Length ? args[languageIndex + 1] : "tr";

            var prompt = File.Exists(promptFile) ? File.ReadAllText(promptFile, Encoding.UTF8).Trim() : "";

            using var factory = WhisperFactory.FromPath(model);
            Console.WriteLine(RuntimePrefix + RuntimeOptions.LoadedLibrary);

            var builder = factory.CreateBuilder()
                .WithThreads(Math.Max(1, Environment.ProcessorCount - 1))
                // Kelime başına bir parça: metin whisper.cpp içinde bütün olarak çözülür, Türkçe harfler bölünmez.
                .WithTokenTimestamps()
                .SplitOnWord()
                .WithMaxSegmentLength(1)
                .WithProgressHandler(p => Console.WriteLine(ProgressPrefix + p));
            builder = language == AutoLanguage ? builder.WithLanguageDetection() : builder.WithLanguage(language);
            if (prompt.Length > 0) builder = builder.WithPrompt(prompt);

            using var processor = builder.Build();
            await using var stream = File.OpenRead(wav);

            var words = new List<SubtitleWord>();
            await foreach (var segment in processor.ProcessAsync(stream))
            {
                var text = segment.Text.Trim();
                if (IsNoise(text)) continue;
                words.Add(new SubtitleWord(text, Math.Round(segment.Start.TotalSeconds, 3), Math.Round(segment.End.TotalSeconds, 3)));
            }

            await File.WriteAllTextAsync(output, JsonSerializer.Serialize(words), new UTF8Encoding(false));
            Console.WriteLine(ProgressPrefix + 100);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    /// <summary>Whisper'ın konuşma olmayan kısımlar için yazdığı "[Müzik]", "(alkış)", "♪" gibi işaretler.</summary>
    public static bool IsNoise(string text) =>
        text.Length == 0 ||
        (text.StartsWith('[') && text.EndsWith(']')) ||
        (text.StartsWith('(') && text.EndsWith(')')) ||
        text.All(c => !char.IsLetterOrDigit(c));
}
