namespace Kesitci.Core.Infrastructure;

public interface IAppLog
{
    string CurrentFile { get; }
    void Info(string message);
    void Error(string message, Exception? ex = null);
}

/// <summary>Günlük log dosyasına yazar: %LOCALAPPDATA%\HookCut\logs\hookcut-yyyy-MM-dd.log</summary>
public sealed class FileLog : IAppLog
{
    private readonly Lock _lock = new();
    private readonly string _dir;

    public FileLog(string dir)
    {
        _dir = dir;
        Directory.CreateDirectory(dir);
        DeleteOldLogs();
    }

    public string CurrentFile => Path.Combine(_dir, $"hookcut-{DateTime.Now:yyyy-MM-dd}.log");

    public void Info(string message) => Write("INFO ", message);

    public void Error(string message, Exception? ex = null) =>
        Write("ERROR", ex is null ? message : $"{message}{Environment.NewLine}{ex}");

    private void Write(string level, string message)
    {
        var line = $"{DateTime.Now:HH:mm:ss.fff} {level} {message}{Environment.NewLine}";
        lock (_lock)
        {
            try { File.AppendAllText(CurrentFile, line); }
            catch (IOException) { /* log yazılamazsa uygulama durmasın */ }
        }
    }

    private void DeleteOldLogs()
    {
        try
        {
            foreach (var file in Directory.GetFiles(_dir, "hookcut-*.log"))
                if (File.GetLastWriteTime(file) < DateTime.Now.AddDays(-14))
                    File.Delete(file);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
