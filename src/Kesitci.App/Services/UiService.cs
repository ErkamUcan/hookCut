using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using Kesitci.App.Views;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;
using Microsoft.Win32;

namespace Kesitci.App.Services;

/// <summary>Pencere, pano ve dosya gezgini gibi arayüze bağlı işler.</summary>
public sealed class UiService(IAppLog log, SettingsService settings)
{
    private static Window? Owner => Application.Current.MainWindow;

    public bool Confirm(string message) =>
        MessageBox.Show(Owner!, message, Strings.AppName, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    /// <summary>Evet → true, Hayır → false, İptal → null.</summary>
    public bool? AskYesNoCancel(string message) =>
        MessageBox.Show(Owner!, message, Strings.AppName, MessageBoxButton.YesNoCancel, MessageBoxImage.Question) switch
        {
            MessageBoxResult.Yes => true,
            MessageBoxResult.No => false,
            _ => null,
        };

    public string? PickFolder(string title, string? initialDirectory)
    {
        var dialog = new OpenFolderDialog { Title = title };
        if (initialDirectory is not null && Directory.Exists(initialDirectory)) dialog.InitialDirectory = initialDirectory;
        return dialog.ShowDialog(Owner) == true ? dialog.FolderName : null;
    }

    public string? PickVideoFile(string? initialDirectory)
    {
        var dialog = new OpenFileDialog { Title = Strings.LocalVideoPickTitle, Filter = Strings.LocalVideoFilter };
        if (initialDirectory is not null && Directory.Exists(initialDirectory)) dialog.InitialDirectory = initialDirectory;
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }

    /// <summary>Uygulamayı yeniden başlatır (ör. arayüz dili değişince).</summary>
    public void Restart()
    {
        try
        {
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true });
            Application.Current.Shutdown();
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            log.Error("Uygulama yeniden başlatılamadı.", ex);
        }
    }

    public void ShowAbout() => new AboutWindow { Owner = Owner }.ShowDialog();

    /// <summary>Bağlantıyı varsayılan tarayıcıda açar.</summary>
    public void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            log.Error("Bağlantı açılamadı: " + url, ex);
        }
    }

    public string? PickSubtitleFile()
    {
        var dialog = new OpenFileDialog { Title = Strings.SubtitlePickTitle, Filter = Strings.SubtitleFileFilter };
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }

    public string? PickImageFile(string title)
    {
        var dialog = new OpenFileDialog { Title = title, Filter = Strings.ImageFilter };
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }

    public SettingsResult ShowSettings(int updateSizeMb, bool modelInstalled, int modelSizeMb)
    {
        var window = new SettingsWindow(settings, this, updateSizeMb, modelInstalled, modelSizeMb) { Owner = Owner };
        if (window.ShowDialog() != true) return SettingsResult.Cancelled;
        if (window.UiLanguageChanged && Confirm(Strings.RestartForLanguage)) return SettingsResult.Restart;
        if (window.UpdateToolsRequested) return SettingsResult.UpdateTools;
        return window.DownloadModelRequested ? SettingsResult.DownloadModel : SettingsResult.Saved;
    }

    public bool TrySetClipboard(string text)
    {
        // Pano başka bir program tarafından kısa süre kilitli olabilir; birkaç kez dene.
        for (var i = 0; i < 5; i++)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (COMException ex)
            {
                log.Error("Panoya yazılamadı.", ex);
                Thread.Sleep(50);
            }
        }
        return false;
    }

    public string? GetClipboardText()
    {
        try
        {
            return Clipboard.ContainsText() ? Clipboard.GetText() : null;
        }
        catch (COMException ex)
        {
            log.Error("Panodan okunamadı.", ex);
            return null;
        }
    }

    public void OpenFolder(string folder) => Start("explorer.exe", folder);

    public void OpenFile(string file)
    {
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or FileNotFoundException)
        {
            log.Error("Dosya açılamadı: " + file, ex);
        }
    }

    private void Start(string exe, string argument)
    {
        try
        {
            var psi = new ProcessStartInfo(exe) { UseShellExecute = false };
            psi.ArgumentList.Add(argument);
            Process.Start(psi);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            log.Error($"{exe} açılamadı: {argument}", ex);
        }
    }

    public static string ReadGeminiPromptFile()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Kesitci.App.Resources.gemini-prompt.txt")
                           ?? throw new InvalidOperationException("gemini-prompt.txt gömülü kaynağı bulunamadı.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

public enum SettingsResult { Cancelled, Saved, UpdateTools, DownloadModel, Restart }

/// <summary>Uygulamanın kendi geçici dosyaları (önizleme kareleri).</summary>
public static class TempFiles
{
    public static string NewPath(string extension)
    {
        Directory.CreateDirectory(AppPaths.TempDir);
        return Path.Combine(AppPaths.TempDir, $"{Guid.NewGuid():N}{extension}");
    }

    public static void Clean()
    {
        try
        {
            if (!Directory.Exists(AppPaths.TempDir)) return;
            foreach (var file in Directory.GetFiles(AppPaths.TempDir))
            {
                try { File.Delete(file); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
        catch (IOException) { }
    }
}
