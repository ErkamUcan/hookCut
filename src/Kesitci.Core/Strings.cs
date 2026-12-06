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
    public const string MenuGemini = "AI talimatları";
    public const string MenuCopyGeminiPrompt = "AI talimatını kopyala";
    public const string MenuCopySuggestionQuestion = "Kesit önerisi iste";
    public const string MenuSettings = "Ayarlar";
    public const string MenuAbout = "Hakkında";
    public const string AboutGitHub = "GitHub sayfası";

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

    // Altyazı: yazıya dökme ve model
    public const string ModelDownloading = "Konuşma tanıma modeli indiriliyor... %{0}";
    public const string ModelDownloadFailed =
        "Konuşma tanıma modeli indirilemedi. İnternet bağlantını kontrol edip tekrar dene.";
    public const string ModelQuestion =
        "Altyazı için konuşma tanıma modeli gerekiyor (yaklaşık {0} MB). Yalnızca bir kez indirilir, internet olmadan da çalışır." +
        "\n\nŞimdi indirilsin mi?";
    public const string TranscribePreparing = "Ses hazırlanıyor...";
    public const string Transcribing = "Konuşma yazıya dökülüyor... %{0}";
    public const string TranscribeFailed =
        "Konuşma yazıya dökülemedi. Tekrar dene; sorun sürerse \"Ayrıntıları göster\"e bak.";
    public const string TranscribeNoSpeech = "Bu kesitte konuşma bulunamadı.";
    public const string TranscribeCanceled = "Yazıya dökme iptal edildi.";
    public const string TermsSaveFailed = "Terim/düzeltme listesi kaydedilemedi.";

    // Adım 3: Görünüm (altyazı)
    public const string StepLook = "Görünüm";
    public const string ContinueButton = "Devam →";
    public const string LookTitle = "Altyazı ve görünüm";
    public const string SubtitlesEnable = "Altyazı ekle";
    public const string TranscribeButton = "Konuşmayı yazıya dök";
    public const string TranscribeHint =
        "Konuşmacının söyledikleri otomatik yazıya dökülür, sonra satırları kolayca düzeltebilirsin. " +
        "İlk seferde konuşma tanıma modeli indirilir (yaklaşık {0} MB).";
    public const string TabLines = "Satırlar";
    public const string TabStyle = "Yazı stili";
    public const string TabTerms = "Terimler";
    public const string LinesHint = "Satıra tıklayınca önizlemede görünür. Kelimeye tıklarsan vurgulanır (renkli ve büyük).";
    public const string Retranscribe = "Yeniden yazıya dök";
    public const string RetranscribeQuestion =
        "Yeniden yazıya dökülünce satırlarda yaptığın değişiklikler kaybolur. Devam edilsin mi?";
    public const string LineHide = "Gizle";
    public const string LineArabic = "Arapça";
    public const string ArabicPlaceholder = "Arapça metni buraya yapıştır (ör. ayet, hadis)";
    public const string MeaningPlaceholder = "Meal / Türkçesi (isteğe bağlı)";
    public const string CorrectionSuggestion = "“{0}” yerine hep “{1}” yazılsın";
    public const string CorrectionAdded = "Düzeltme listeye eklendi; bundan sonra otomatik düzeltilecek.";
    public const string StylePreset = "Hazır stil";
    public const string StyleFont = "Yazı tipi";
    public const string StyleSize = "Boyut";
    public const string StylePosition = "Yükseklik";
    public const string StyleColor = "Vurgu rengi";
    public const string StyleHighlightWord = "O an söylenen kelimeyi renklendir";
    public const string StyleUppercase = "BÜYÜK HARF";
    public const string StyleBox = "Arkasına koyu kutu";
    public const string StyleRemembered = "Seçtiğin stil hatırlanır; sonraki videolarda da aynısı gelir.";
    public const string TermsTitle = "Terim ekle";
    public const string TermsHint =
        "Doğru yazılmasını istediğin kelimeler (isimler, dini terimler). Bir sonraki yazıya dökmede kullanılır.";
    public const string AddButton = "Ekle";
    public const string CorrectionTitle = "Düzeltme ekle";
    public const string CorrectionWrong = "Yanlış yazılan";
    public const string CorrectionRight = "Doğrusu";
    public const string CorrectionHint = "Hep yanlış çıkan bir kelime için. Bu altyazıya da hemen uygulanır.";
    public const string OpenTermsFile = "Terim listesini aç";
    public const string OpenCorrectionsFile = "Düzeltme listesini aç";
    public const string TermAdded = "Terim eklendi.";
    public const string PreviewMoment = "Önizleme anı";
    public const string NoSubtitleLines = "Gösterilecek altyazı satırı yok; video altyazısız oluşturulacak.";

    public const string PlaybackPreviewFailed = "Oynatma önizlemesi hazırlanamadı.";

    // Görünüm: logo, çerçeve, abone ol, oynatma
    public const string TabSubtitles = "Altyazı";
    public const string TabLogo = "Logo";
    public const string TabFrame = "Çerçeve";
    public const string TabSubscribe = "Abone ol";
    public const string PositionTopLeft = "Sol üst";
    public const string PositionTopCenter = "Orta üst";
    public const string PositionTopRight = "Sağ üst";
    public const string PositionCenter = "Orta";
    public const string PositionBottomLeft = "Sol alt";
    public const string PositionBottomCenter = "Orta alt";
    public const string PositionBottomRight = "Sağ alt";
    public const string LayerPosition = "Konum";
    public const string LayerSize = "Boyut";
    public const string LogoEnable = "Logo ekle";
    public const string LogoPick = "Logo seç...";
    public const string LogoChange = "Başka logo seç...";
    public const string LogoPickTitle = "Logo ya da resim seç";
    public const string LogoHint =
        "İpucu: arka planı şeffaf bir PNG kullan. Şeffaf olmayan resim videoda beyaz/renkli bir kutu gibi görünür.";
    public const string LogoNotTransparent =
        "Bu resmin arka planı şeffaf değil, videoda kutu gibi görünecek. Arka planı şeffaf (PNG) bir logo kullanman önerilir.";
    public const string LogoOpacity = "Saydamlık";
    public const string LogoFailed = "Resim eklenemedi. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.";
    public const string ImageFilter = "Resimler|*.png;*.jpg;*.jpeg;*.webp;*.bmp|Tüm dosyalar|*.*";
    public const string FrameEnable = "Çerçeve ekle";
    public const string FrameCustom = "Kendi çerçevem...";
    public const string FramePickTitle = "Çerçeve resmi seç (1080x1920, ortası şeffaf PNG)";
    public const string FrameHint = "Kendi çerçeveni kullanacaksan: 1080x1920 boyutunda, ortası şeffaf bir PNG.";
    public const string SubscribeEnable = "Abone ol animasyonu ekle";
    public const string SubscribeWhen = "Ne zaman görünsün";
    public const string SubscribeAtStart = "Başta";
    public const string SubscribeAtEnd = "Sonda";
    public const string SubscribeBoth = "Başta ve sonda";
    public const string SubscribeShow = "Önizlemede göster";
    public const string SubscribeHint = "Animasyon 3 saniye sürer. Görmek için \"Önizlemede göster\" ya da \"Oynat\".";
    public const string PlayPreview = "▶ Oynat";
    public const string StopPreview = "■ Durdur";
    public const string PlaybackPreparing = "Önizleme hazırlanıyor...";

    // Ayarlar: dil, model, hakkında
    public const string SettingsLanguage = "Konuşma dili (altyazı)";
    public const string SettingsLanguageHint = "Konuşmacının dili. Genelde Türkçe; tamamen Arapça bir kayıt için Arapça seç.";
    public const string LanguageTurkish = "Türkçe";
    public const string LanguageArabic = "Arapça";
    public const string LanguageEnglish = "İngilizce";
    public const string LanguageAuto = "Otomatik algıla";
    public const string SettingsModel = "Konuşma tanıma modeli (altyazı için)";
    public const string SettingsModelInstalled = "Kurulu ✓ — altyazı internetsiz çalışır.";
    public const string SettingsModelMissing = "Kurulu değil. İlk altyazıda indirilir ya da şimdi indirebilirsin.";
    public const string SettingsModelDownload = "Şimdi indir ({0} MB)";
    public const string ModelInstalled = "Konuşma tanıma modeli kuruldu.";
    public const string AboutButton = "Hakkında ve lisanslar";
    public const string FinishWithoutText = "Metinsiz bitir →";
    public const string FinishWithoutTextHint = "AI metni olmadan bitir; klasör kod adıyla kalır.";

    public const string AboutVersion = "Sürüm {0}";
    public const string AboutUsageNote =
        "Kesitçi'yi kendi videoların ya da kullanma iznin olan içerikler için kullan. Başkasına ait videoları indirmek ve " +
        "yayımlamak YouTube kurallarına ve telif haklarına aykırı olabilir.";
    public const string AboutLicensesTitle = "Kullanılan ücretsiz yazılımlar ve lisansları";
    public const string AboutLicenses =
        "• ffmpeg / ffprobe — GPL (BtbN derlemesi, ilk açılışta resmi GitHub sayfasından indirilir)\n" +
        "• yt-dlp — Unlicense (kamu malı)\n" +
        "• Deno — MIT\n" +
        "• whisper.cpp ve Whisper.net — MIT\n" +
        "• Whisper large-v3-turbo modeli (OpenAI) — MIT\n" +
        "• Yazı tipleri: Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri — SIL Open Font License 1.1\n" +
        "• Microsoft Visual C++ çalışma zamanı — Microsoft'un dağıtılabilir bileşeni\n" +
        "• .NET, WPF — MIT\n" +
        "• CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT\n" +
        "• CliWrap — MIT\n\n" +
        "Çerçeveler ve abone ol animasyonları uygulamanın kendisi tarafından çizilir.";

    // Adım 3
    public const string Step3Title = "AI metnini yapıştır";
    public const string CopyMinutesButton = "Dakikaları kopyala";
    public const string PasteButton = "Panodan yapıştır";
    public const string GeminiTextPlaceholder = "Yapay zekânın (ChatGPT, Gemini vb.) cevabını buraya yapıştır";
    public const string SaveButton = "Kaydet";
    public const string BackToFrameButton = "← Kadrajı değiştir";
    public const string NewNamePreview = "Yeni ad: {0}";
    public const string GeminiNotRecognized = "Bu, AI talimatıyla alınmış bir cevaba benzemiyor. \"Başlık Önerileri\" ve \"Dosya Adı\" başlıkları bulunamadı.";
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
    public const string GeminiPromptCopied = "Kopyalandı. Kullandığın yapay zekâda (ChatGPT, Gemini vb.) yeni bir sohbete ya da özel talimatlara yapıştır.";
    public const string ClipboardEmpty = "Panoda metin yok. Önce yapay zekânın cevabını kopyala.";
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
