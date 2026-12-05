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

    public string? PickFolder(string title, string? initialDirectory)
    {
        var dialog = new OpenFolderDialog { Title = title };
        if (initialDirectory is not null && Directory.Exists(initialDirectory)) dialog.InitialDirectory = initialDirectory;
        return dialog.ShowDialog(Owner) == true ? dialog.FolderName : null;
    }

    public bool ShowSettings()
    {
        var window = new SettingsWindow(settings, this) { Owner = Owner };
        return window.ShowDialog() == true;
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
