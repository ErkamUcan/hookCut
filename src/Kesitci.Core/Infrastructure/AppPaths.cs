namespace Kesitci.Core.Infrastructure;

public static class AppPaths
{
    /// <summary>Uygulamanın veri klasörlerinin adı (%LOCALAPPDATA% ve %APPDATA% altında).</summary>
    public const string FolderName = "HookCut";

    /// <summary>Uygulamanın eski adı (Kesitçi). Bu adla kalmış veriler açılışta yeni ada taşınır.</summary>
    private const string OldFolderName = "Kesitci";

    private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static string Roaming => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    /// <summary>
    /// Yeni klasör yoksa ama eski adla klasör varsa (taşıma başarısız olduysa) eskisi kullanılmaya devam edilir;
    /// böylece araçlar ve model yeniden indirilmez, ayarlar kaybolmaz.
    /// </summary>
    private static string Pick(string baseDir)
    {
        var current = Path.Combine(baseDir, FolderName);
        var old = Path.Combine(baseDir, OldFolderName);
        return !Directory.Exists(current) && Directory.Exists(old) ? old : current;
    }

    public static string LocalRoot => Pick(Local);

    public static string ToolsDir => Path.Combine(LocalRoot, "tools");
    public static string LogsDir => Path.Combine(LocalRoot, "logs");
    public static string TempDir => Path.Combine(LocalRoot, "temp");
    public static string ModelsDir => Path.Combine(LocalRoot, "models");

    /// <summary>
    /// ffmpeg'in altyazı (ass) filtresi bu klasörde çalıştırılır; altyazı dosyası ve yazı tipleri göreli adla verilir,
    /// böylece Windows yolu filtre içinde kaçırılmak zorunda kalmaz.
    /// </summary>
    public static string RenderDir => Path.Combine(LocalRoot, "render");

    /// <summary>Kullanıcının düzenleyebileceği dosyalar (ayarlar, terimler.txt, duzeltmeler.txt, logo).</summary>
    public static string UserDataDir => Pick(Roaming);

    public static string SettingsFile => Path.Combine(UserDataDir, "ayarlar.json");

    public static string DefaultOutputRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Shorts");

    /// <summary>
    /// Eski adla (Kesitci) duran veri klasörlerini yeni ada taşır ve ayarlardaki klasör yollarını günceller.
    /// Aynı diskte taşıma anında biter; başarısız olursa (ör. dosya açık) eski klasör kullanılmaya devam edilir.
    /// </summary>
    public static void MigrateFromOldName(IAppLog? log = null)
    {
        foreach (var baseDir in new[] { Local, Roaming })
        {
            var old = Path.Combine(baseDir, OldFolderName);
            var current = Path.Combine(baseDir, FolderName);
            if (!Directory.Exists(old) || Directory.Exists(current)) continue;
            try
            {
                Directory.Move(old, current);
                log?.Info($"Veri klasörü yeni ada taşındı: {old} → {current}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                log?.Error("Veri klasörü taşınamadı, eski klasör kullanılmaya devam edilecek: " + old, ex);
            }
        }

        // Ayarlarda kayıtlı yollar (logo, özel çerçeve) eski klasörü gösteriyorsa düzelt.
        var settings = Path.Combine(Roaming, FolderName, "ayarlar.json");
        if (!File.Exists(settings)) return;
        try
        {
            var json = File.ReadAllText(settings);
            var updated = json;
            foreach (var baseDir in new[] { Local, Roaming })
            {
                var oldEscaped = Path.Combine(baseDir, OldFolderName).Replace("\\", "\\\\") + "\\\\";
                var newEscaped = Path.Combine(baseDir, FolderName).Replace("\\", "\\\\") + "\\\\";
                updated = updated.Replace(oldEscaped, newEscaped, StringComparison.OrdinalIgnoreCase);
            }
            if (updated != json) File.WriteAllText(settings, updated, new System.Text.UTF8Encoding(false));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log?.Error("Ayarlardaki yollar güncellenemedi.", ex);
        }
    }
}
