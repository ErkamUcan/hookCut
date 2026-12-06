namespace Kesitci.Core.Infrastructure;

public static class AppPaths
{
    private static string LocalRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kesitci");

    public static string ToolsDir => Path.Combine(LocalRoot, "tools");
    public static string LogsDir => Path.Combine(LocalRoot, "logs");
    public static string TempDir => Path.Combine(LocalRoot, "temp");
    public static string ModelsDir => Path.Combine(LocalRoot, "models");

    /// <summary>
    /// ffmpeg'in altyazı (ass) filtresi bu klasörde çalıştırılır; altyazı dosyası ve yazı tipleri göreli adla verilir,
    /// böylece Windows yolu filtre içinde kaçırılmak zorunda kalmaz.
    /// </summary>
    public static string RenderDir => Path.Combine(LocalRoot, "render");

    /// <summary>Kullanıcının düzenleyebileceği dosyalar (terimler.txt, duzeltmeler.txt).</summary>
    public static string UserDataDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kesitci");

    public static string SettingsFile =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kesitci", "ayarlar.json");

    public static string DefaultOutputRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Shorts");
}
