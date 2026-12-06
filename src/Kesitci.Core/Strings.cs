namespace Kesitci.Core;

/// <summary>Kullanıcının gördüğü bütün metinler burada toplanır.</summary>
public static class Strings
{
    public const string AppName = "Kesitçi";

    // Adımlar
    public const string StepClip = "Kesit";
    public const string StepFrame = "Kadraj";
    public const string StepText = "Metin";

    // Üst menü
    public const string MenuOpenFolder = "Klasör aç";
    public const string MenuGemini = "Gemini";
    public const string MenuCopyGeminiPrompt = "Gemini talimatını kopyala";
    public const string MenuCopySuggestionQuestion = "Kesit önerisi iste";
    public const string MenuSettings = "Ayarlar";

    // Araç kontrolü
    public const string ToolsMissingTitle = "Bazı araçlar eksik";
    public const string ToolsMissingBody =
        "Kesitçi'nin video indirip düzenleyebilmesi için birkaç ücretsiz yardımcı araç gerekiyor. " +
        "Bunları resmi sitelerinden indirip kendi klasörüne kuracağım; bilgisayarına başka bir şey kurulmaz.";
    public const string ToolsInstallButton = "Araçları indir (yaklaşık {0} MB)";
    public const string ToolsOpenFolder = "Araç klasörünü aç";
    public const string ToolsRecheck = "Tekrar kontrol et";
    public const string ToolDownloadProgress = "{0} indiriliyor... %{1} ({2}/{3})";
    public const string ToolInstalling = "{0} kuruluyor...";
    public const string ToolInstallFailed =
        "{0} indirilemedi. İnternet bağlantını kontrol edip tekrar dene. Sorun sürerse \"Ayrıntıları göster\"e bak.";
    public const string ToolsInstalled = "Araçlar hazır. Başlayabilirsin!";
    public const string ToolsUpdated = "Araçlar güncellendi.";
    public const string ToolYtDlpMissing = "yt-dlp bulunamadı (videoları indirmek için gerekli).";
    public const string ToolFfmpegMissing = "ffmpeg bulunamadı (videoyu kesmek ve dikey hale getirmek için gerekli).";
    public const string ToolFfprobeMissing = "ffprobe bulunamadı (video bilgilerini okumak için gerekli, ffmpeg ile birlikte gelir).";
    public const string ToolDenoMissing = "deno bulunamadı (YouTube'dan indirme yapabilmek için yt-dlp'nin ihtiyacı var).";

    // Adım 1
    public const string Step1Title = "YouTube linkini ve kesit aralığını gir";
    public const string Step1LocalTitle = "Kesit aralığını gir";
    public const string LinkLabel = "YouTube linki";
    public const string StartLabel = "Başlangıç";
    public const string EndLabel = "Bitiş";
    public const string TimeHint = "Örnek: 13:39  ya da  13:39-14:39 yapıştır";
    public const string DownloadButton = "İndir";
    public const string LinkInvalid = "Bu bir YouTube linkine benzemiyor.";
    public const string TimeInvalid = "Zamanı anlayamadım. Örnek: 13:39 ya da 1:02:10";
    public const string EndBeforeStart = "Bitiş, başlangıçtan sonra olmalı.";
    public const string ResumeText = "Yarım kalan bir kesit var: {0}";
    public const string ResumeButton = "Devam et";
    public const string ResumeDismiss = "Kapat";

    public const string PickLocalVideo = "ya da bilgisayardan video seç";
    public const string LocalVideoLabel = "Bilgisayardaki video";
    public const string LocalVideoChange = "Başka video seç";
    public const string LocalVideoRemove = "YouTube linkine dön";
    public const string LocalVideoPickTitle = "Kesit alınacak videoyu seç";
    public const string LocalVideoFilter = "Videolar|*.mp4;*.mov;*.mkv;*.avi;*.webm;*.m4v;*.wmv;*.mts;*.m2ts;*.3gp|Tüm dosyalar|*.*";
    public const string LocalTimeHint = "Boş bırakırsan videonun tamamı alınır. Örnek: 13:39  ya da  13:39-14:39 yapıştır";
    public const string LocalVideoMissing = "Seçilen video bulunamadı. Taşınmış ya da silinmiş olabilir; tekrar seç.";
    public const string CutButton = "Kesiti al";

    // İndirme
    public const string DownloadPreparing = "Video bilgileri alınıyor...";
    public const string DownloadProgress = "Video indiriliyor... %{0}";
    public const string DownloadFailed =
        "Video indirilemedi. Link doğru mu? İnternet bağlantını kontrol et. Sorun sürerse Ayarlar → Araçları güncelle.";
    public const string DownloadUnavailable = "Bu video açılamıyor (gizli ya da kaldırılmış olabilir). Linki kontrol et.";
    public const string DownloadBlocked =
        "YouTube indirmeye izin vermedi. Biraz bekleyip tekrar dene. Sorun sürerse Ayarlar → Araçları güncelle.";
    public const string DownloadNoInternet = "YouTube'a bağlanılamadı. İnternet bağlantını kontrol edip tekrar dene.";
    public const string DownloadCanceled = "İndirme iptal edildi.";

    // Bilgisayardan kesim
    public const string LocalProbing = "Video okunuyor...";
    public const string LocalCutProgress = "Kesit alınıyor... %{0}";
    public const string LocalCutFailed = "Videodan kesit alınamadı. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.";
    public const string LocalCutCanceled = "Kesit alma iptal edildi.";
    public const string LocalStartAfterEnd = "Başlangıç, videonun sonundan sonra. Bu video {0} uzunluğunda.";

    // Kesit önizlemesi (Adım 1)
    public const string PreviewAudioLoading = "Önizleme için ses alınıyor... %{0}";
    public const string PreviewAudioFailed = "Önizleme yüklenemedi. Kesiti yine de indirebilirsin.";
    public const string PreviewRetry = "Tekrar dene";
    public const string PreviewAudioOnly = "Yalnızca ses önizlemesi";
    public const string PreviewPlay = "▶ Oynat";
    public const string PreviewPause = "❚❚ Durdur";
    public const string PreviewPlayStart = "▶ Başlangıcı dinle";
    public const string PreviewPlayEnd = "▶ Bitişi dinle";
    public const string PreviewSetStart = "Başlangıç burası";
    public const string PreviewSetEnd = "Bitiş burası";
    public const string PreviewHint = "−/+ ile saniye saniye ayarla (klavyede ↑/↓, Shift ile 5 sn). Her değişiklikte o kısım çalar.";
    public const string Minus = "−";
    public const string Plus = "+";

    // Adım 2
    public const string Step2Title = "Konuşmacıyı kadraja al";
    public const string Step2Hint = "Kaydırıcıyla ya da soldaki resme tıklayarak kadrajı konuşmacının üstüne getir.";
    public const string Step2RememberedHint =
        "Kadraj, bu videodaki önceki kesitine göre ayarlandı. Gerekirse kaydırıcıyla ya da resme tıklayarak düzelt.";
    public const string PreviewLoading = "Önizleme hazırlanıyor...";
    public const string HorizontalLabel = "Yatay kesit";
    public const string VerticalLabel = "Shorts görünümü";
    public const string BackButton = "← Geri";
    public const string BackDeleteQuestion =
        "Kesit girişine geri dönülüyor. İndirilen kesit ({0}) silinsin mi?\n\n" +
        "Evet: kesit silinir.  Hayır: kesit klasörde kalır.  İptal: bu ekranda kal.";
    public const string RenderButton = "Dikey videoyu oluştur";
    public const string RenderProgress = "Dikey video oluşturuluyor... %{0}";
    public const string RenderFailed = "Dikey video oluşturulamadı. Ayrıntıları göster'e basıp kayda bakabilirsin.";
    public const string RenderCanceled = "Dikey video oluşturma iptal edildi.";
    public const string RenderOverwriteQuestion = "Bu kesitin dikey videosu zaten var. Yenisiyle değiştirilsin mi?";
    public const string PreviewFailed = "Videodan önizleme karesi alınamadı. Dosya bozuk olabilir.";
    public const string ProbeFailed = "Video dosyası okunamadı. Dosya bozuk ya da yarım inmiş olabilir.";

    // Adım 3
    public const string Step3Title = "Gemini metnini yapıştır";
    public const string CopyMinutesButton = "Dakikaları kopyala";
    public const string PasteButton = "Panodan yapıştır";
    public const string GeminiTextPlaceholder = "Gemini cevabını buraya yapıştır";
    public const string SaveButton = "Kaydet";
    public const string BackToFrameButton = "← Kadrajı değiştir";
    public const string NewNamePreview = "Yeni ad: {0}";
    public const string GeminiNotRecognized = "Bu bir Gemini cevabına benzemiyor. \"Başlık Önerileri\" ve \"Dosya Adı\" başlıkları bulunamadı.";
    public const string GeminiFileNameMissing = "\"Dosya Adı\" başlığının altında bir ad bulunamadı.";
    public const string GeminiOtherClipWarning = "Dikkat: Bu metin başka bir kesite ait olabilir (ad {0} ile başlıyor, bu kesit {1}).";
    public const string TxtOverwriteQuestion = "\"{0}\" zaten var. Yeni metinle değiştirilsin mi?";
    public const string RenameFailed =
        "Metin kaydedildi ama video dosyaları ya da klasör yeniden adlandırılamadı. " +
        "Video başka bir programda açık olabilir; kapatıp tekrar \"Kaydet\"e bas.";
    public const string TargetFileExists = "Metin kaydedildi ama \"{0}\" adında bir dosya zaten olduğu için videolar yeniden adlandırılmadı.";
    public const string SaveFailed = "Metin kaydedilemedi. Klasöre yazma izni olmayabilir.";

    // Bitti
    public const string DoneNewClip = "Yeni kesit";
    public const string DoneSameVideo = "Aynı videodan yeni kesit";
    public const string DoneOpenFolder = "Klasörü aç";
    public static readonly string[] Congrats =
    [
        "Bir Shorts daha hazır!",
        "Temiz iş. Sıradaki kesit hangisi?",
        "Harika, bu da tamam.",
        "Kesit hazır, eline sağlık!",
        "Bir tane daha bitti. Devam mı?",
        "Güzel oldu. Yükleme zamanı!",
    ];

    // Genel
    public const string Cancel = "İptal";
    public const string ShowDetails = "Ayrıntıları göster";
    public const string Close = "Kapat";
    public const string Copied = "Kopyalandı.";
    public const string GeminiPromptCopied = "Kopyalandı. Gemini'da yeni bir sohbete ya da Gem talimatına yapıştır.";
    public const string ClipboardEmpty = "Panoda metin yok. Önce Gemini cevabını kopyala.";
    public const string ClipboardFailed = "Panoya erişilemedi. Bir saniye sonra tekrar dene.";
    public const string UnexpectedError = "Beklenmeyen bir sorun oluştu. Ayrıntıları göster'e basıp kayda bakabilirsin.";
    public const string ExitWhileBusyQuestion = "Bir işlem sürüyor. İptal edip çıkılsın mı?";
    public const string LoadFolderTitle = "Kesit klasörünü seç";
    public const string LoadFolderNoVideo = "Bu klasörde yatay bir kesit videosu (.mp4) bulunamadı.";
    public const string LoadFolderManyVideos = "Bu klasörde birden fazla yatay video var. Hangisinin kesit olduğunu anlayamadım.";
    public const string LoadFolderFailed = "Klasör açılamadı.";

    // Ayarlar
    public const string SettingsTitle = "Ayarlar";
    public const string SettingsOutputRoot = "Kayıt klasörü";
    public const string SettingsChange = "Değiştir...";
    public const string SettingsResetDefault = "Varsayılana dön";
    public const string SettingsZoom = "Yakınlık";
    public const string SettingsZoomHint = "Konuşmacının dikey videoda ne kadar büyük görüneceği. Varsayılan: 1400";
    public const string SettingsFixedTags = "Sabit etiketler";
    public const string SettingsFixedTagsHint = "Her videoda kullandığın etiketler. Örnek: #kanaladi #konu";
    public const string SettingsUpdateTools = "Araçları güncelle";
    public const string SettingsUpdateToolsHint =
        "YouTube'dan indirme bozulursa buna bas: yt-dlp ve deno'nun en yeni sürümü indirilir (yaklaşık {0} MB).";
    public const string SettingsOpenLogs = "Kayıt (log) klasörünü aç";
    public const string SettingsSave = "Kaydet";
    public const string SettingsCancel = "Vazgeç";
}
