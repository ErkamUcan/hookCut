namespace Kesitci.Core.Infrastructure;

public static class AppPaths
{
    private static string LocalRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kesitci");

    public static string ToolsDir => Path.Combine(LocalRoot, "tools");
    public static string LogsDir => Path.Combine(LocalRoot, "logs");
    public static string TempDir => Path.Combine(LocalRoot, "temp");

    public static string SettingsFile =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kesitci", "ayarlar.json");

    public static string DefaultOutputRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Shorts");
}
