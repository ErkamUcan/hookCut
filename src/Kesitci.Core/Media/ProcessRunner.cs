using System.Text;
using CliWrap;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Core.Media;

public sealed record ProcessResult(int ExitCode, string Output)
{
    public bool Success => ExitCode == 0;
}

/// <summary>Harici araçları CliWrap ile çalıştırır; komutu ve tüm çıktıyı loglar.</summary>
public sealed class ProcessRunner(IAppLog log)
{
    private const int MaxKeptLines = 400;

    public async Task<ProcessResult> RunAsync(
        string exe,
        IReadOnlyList<string> args,
        Action<string>? onLine,
        CancellationToken ct,
        string? workingDirectory = null,
        IReadOnlyDictionary<string, string?>? environment = null)
    {
        var commandText = $"\"{exe}\" " + string.Join(" ", args.Select(a => a.Contains(' ') ? $"\"{a}\"" : a));
        log.Info("Çalıştırılıyor: " + commandText);

        var kept = new Queue<string>();
        var outputLog = new StringBuilder();
        var sync = new Lock();

        void HandleLine(string line)
        {
            lock (sync)
            {
                outputLog.AppendLine(line);
                kept.Enqueue(line);
                if (kept.Count > MaxKeptLines) kept.Dequeue();
            }
            onLine?.Invoke(line);
        }

        var command = Cli.Wrap(exe)
            .WithArguments(args)
            .WithValidation(CommandResultValidation.None)
            .WithStandardOutputPipe(PipeTarget.ToDelegate(HandleLine, Encoding.UTF8))
            .WithStandardErrorPipe(PipeTarget.ToDelegate(HandleLine, Encoding.UTF8));

        if (workingDirectory is not null) command = command.WithWorkingDirectory(workingDirectory);
        if (environment is not null) command = command.WithEnvironmentVariables(environment);

        try
        {
            var result = await command.ExecuteAsync(ct);
            log.Info($"Bitti (çıkış kodu {result.ExitCode}). Çıktı:{Environment.NewLine}{outputLog}");
            lock (sync) return new ProcessResult(result.ExitCode, string.Join("\n", kept));
        }
        catch (OperationCanceledException)
        {
            log.Info($"İptal edildi. Çıktı:{Environment.NewLine}{outputLog}");
            throw;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.Error($"Çalıştırılamadı: {commandText}{Environment.NewLine}{outputLog}", ex);
            throw;
        }
    }
}
