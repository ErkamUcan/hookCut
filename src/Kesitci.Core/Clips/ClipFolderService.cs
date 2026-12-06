using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Text;

namespace Kesitci.Core.Clips;

public sealed record SaveTextResult(bool Saved, string? Warning);

public interface IClipFolderService
{
    /// <summary>Kök altında kod adıyla yeni bir klasör açar; aynı ad varsa _2, _3... ekler.</summary>
    string CreateFolder(string root, string code);

    /// <summary>Uygulamanın bu oturumda indirdiği bir kesitin klasörünü siler (başarısız indirme ya da kullanıcı onayıyla).</summary>
    void DeleteFolder(string folder);

    void SaveState(Clip clip);

    /// <summary>kesit.json'dan ya da (yoksa) klasördeki tek yatay mp4'ten kesiti yükler.</summary>
    Clip Load(string folder);

    /// <summary>Metni txt olarak kaydeder, videoları ve klasörü yeni ada göre yeniden adlandırır.</summary>
    SaveTextResult SaveText(Clip clip, string baseName, string text, Func<string, bool> confirmOverwrite);
}

public sealed partial class ClipFolderService(IAppLog log) : IClipFolderService
{
    public const string StateFileName = "kesit.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

    public string CreateFolder(string root, string code)
    {
        Directory.CreateDirectory(root);
        var folder = Path.Combine(root, code);
        for (var i = 2; Directory.Exists(folder) || File.Exists(folder); i++)
            folder = Path.Combine(root, $"{code}_{i}");

        Directory.CreateDirectory(folder);
        log.Info("Klasör oluşturuldu: " + folder);
        return folder;
    }

    public void DeleteFolder(string folder)
    {
        try
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
            log.Info("Klasör silindi: " + folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Klasör silinemedi: " + folder, ex);
        }
    }

    public void SaveState(Clip clip)
    {
        var path = Path.Combine(clip.Folder, StateFileName);
        File.WriteAllText(path, JsonSerializer.Serialize(clip.State, JsonOptions), Utf8NoBom);
    }

    public Clip Load(string folder)
    {
        var statePath = Path.Combine(folder, StateFileName);
        if (File.Exists(statePath))
        {
            try
            {
                var state = JsonSerializer.Deserialize<ClipState>(File.ReadAllText(statePath));
                if (state is not null && File.Exists(Path.Combine(folder, state.HorizontalFile)))
                    return new Clip(folder, state);
            }
            catch (JsonException ex)
            {
                log.Error("kesit.json okunamadı, klasör içeriğinden yükleniyor: " + statePath, ex);
            }
        }

        return LoadWithoutState(folder);
    }

    private static Clip LoadWithoutState(string folder)
    {
        var horizontals = Directory.GetFiles(folder, "*.mp4")
            .Select(Path.GetFileName)
            .OfType<string>()
            .Where(f => !f.EndsWith(" - dikey.mp4", StringComparison.OrdinalIgnoreCase) &&
                        !f.EndsWith(".yapiliyor.mp4", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (horizontals.Count == 0) throw new UserFacingException(Strings.LoadFolderNoVideo);
        if (horizontals.Count > 1) throw new UserFacingException(Strings.LoadFolderManyVideos);

        var file = horizontals[0];
        var baseName = Path.GetFileNameWithoutExtension(file);
        var state = new ClipState { HorizontalFile = file };

        var codeMatch = CodeRegex().Match(baseName);
        if (!codeMatch.Success) codeMatch = CodeRegex().Match(Path.GetFileName(folder));
        if (codeMatch.Success &&
            TimeParser.TryParseCode(codeMatch.Groups[1].Value, out var start) &&
            TimeParser.TryParseCode(codeMatch.Groups[2].Value, out var end))
        {
            state.Code = Clip.BuildCode(start, end);
            state.Start = TimeParser.Format(start);
            state.End = TimeParser.Format(end);
        }

        if (File.Exists(Path.Combine(folder, Clip.VerticalFileName(baseName))))
            state.VerticalFile = Clip.VerticalFileName(baseName);
        if (File.Exists(Path.Combine(folder, baseName + ".txt")))
            state.TextFile = baseName + ".txt";

        return new Clip(folder, state);
    }

    public SaveTextResult SaveText(Clip clip, string baseName, string text, Func<string, bool> confirmOverwrite)
    {
        var txtName = baseName + ".txt";
        var txtPath = Path.Combine(clip.Folder, txtName);

        // Daha önce başka adla kaydedilmiş metin varsa önce onu yeni ada taşı; böylece eski metin
        // sessizce kaybolmaz, değiştirmek için aşağıda yine onay istenir.
        if (clip.TextPath is { } oldTxt && File.Exists(oldTxt) && !SamePath(oldTxt, txtPath) && !File.Exists(txtPath))
            File.Move(oldTxt, txtPath);

        if (File.Exists(txtPath) && File.ReadAllText(txtPath) != text && !confirmOverwrite(txtName))
            return new SaveTextResult(false, null);

        try
        {
            File.WriteAllText(txtPath, text, Utf8NoBom);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Metin kaydedilemedi: " + txtPath, ex);
            throw new UserFacingException(Strings.SaveFailed, ex);
        }

        clip.State.TextFile = txtName;
        log.Info("Metin kaydedildi: " + txtPath);

        var warning = RenameVideos(clip, baseName);
        if (warning is null) warning = RenameFolder(clip, baseName);

        TrySaveState(clip);
        return new SaveTextResult(true, warning);
    }

    private string? RenameVideos(Clip clip, string baseName)
    {
        var renames = new List<(string From, string To, Action Apply)>();

        var newHorizontal = baseName + ".mp4";
        if (clip.State.HorizontalFile != newHorizontal)
            renames.Add((clip.HorizontalPath, Path.Combine(clip.Folder, newHorizontal), () => clip.State.HorizontalFile = newHorizontal));

        if (clip.HasVertical)
        {
            var newVertical = Clip.VerticalFileName(baseName);
            if (clip.State.VerticalFile != newVertical)
                renames.Add((clip.VerticalPath!, Path.Combine(clip.Folder, newVertical), () => clip.State.VerticalFile = newVertical));
        }

        if (clip.SubtitlePath is { } srt && File.Exists(srt))
        {
            var newSrt = baseName + ".srt";
            if (clip.State.SubtitleFile != newSrt)
                renames.Add((srt, Path.Combine(clip.Folder, newSrt), () => clip.State.SubtitleFile = newSrt));
        }

        foreach (var (from, to, _) in renames)
            if (File.Exists(to) && !SamePath(from, to))
                return string.Format(Strings.TargetFileExists, Path.GetFileName(to));

        try
        {
            foreach (var (from, to, apply) in renames)
            {
                File.Move(from, to);
                apply();
                log.Info($"Yeniden adlandırıldı: {from} → {to}");
            }
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Video yeniden adlandırılamadı.", ex);
            return Strings.RenameFailed;
        }
    }

    private string? RenameFolder(Clip clip, string baseName)
    {
        var parent = Path.GetDirectoryName(clip.Folder)!;
        var target = Path.Combine(parent, baseName);
        if (SamePath(clip.Folder, target) && Path.GetFileName(clip.Folder) == baseName) return null;

        for (var i = 2; (Directory.Exists(target) || File.Exists(target)) && !SamePath(clip.Folder, target); i++)
            target = Path.Combine(parent, $"{baseName} ({i})");

        try
        {
            Directory.Move(clip.Folder, target);
            log.Info($"Klasör yeniden adlandırıldı: {clip.Folder} → {target}");
            clip.Folder = target;
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("Klasör yeniden adlandırılamadı: " + clip.Folder, ex);
            return Strings.RenameFailed;
        }
    }

    private void TrySaveState(Clip clip)
    {
        try { SaveState(clip); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.Error("kesit.json yazılamadı.", ex);
        }
    }

    private static bool SamePath(string a, string b) =>
        string.Equals(Path.GetFullPath(a).TrimEnd('\\'), Path.GetFullPath(b).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"^(\d+)_(\d+)")]
    private static partial Regex CodeRegex();
}
