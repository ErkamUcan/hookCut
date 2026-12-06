namespace Kesitci.Core;

/// <summary>Kullanıcının gördüğü bütün metinler burada toplanır.</summary>
public static class Strings
{
    /// <summary>Arayüz dili; açılışta ayarlardan okunur (değişince uygulama yeniden başlatılır).</summary>
    public static UiLanguage Language { get; set; } = UiLanguage.Turkish;

    private static string L(string tr, string en) => Language == UiLanguage.English ? en : tr;

    public static string SettingsUiLanguage => L("Arayüz dili", "App language");
    public static string SettingsUiLanguageHint => L("Menüler, butonlar ve mesajların dili.", "Language of menus, buttons and messages.");
    public static string UiLanguageTurkish => L("Türkçe", "Türkçe (Turkish)");
    public static string UiLanguageEnglish => L("English (İngilizce)", "English");
    public static string RestartForLanguage => L("Dil değişikliği için HookCut yeniden başlatılsın mı?", "Restart HookCut to apply the new language?");
    public static string PresetClassic => L("Klasik", "Classic");
    public static string PresetBoxed => L("Kutulu", "Boxed");
    public static string PresetUppercase => L("Büyük harf", "Uppercase");
    public static string PresetElegant => L("Zarif", "Elegant");
    public static string PresetPlain => L("Sade", "Plain");
    public static string ColorYellow => L("Sarı", "Yellow");
    public static string ColorGreen => L("Yeşil", "Green");
    public static string ColorOrange => L("Turuncu", "Orange");
    public static string ColorRed => L("Kırmızı", "Red");
    public static string ColorBlue => L("Mavi", "Blue");
    public static string ColorPink => L("Pembe", "Pink");
    public static string FrameThinWhite => L("İnce beyaz", "Thin white");
    public static string FrameGold => L("Altın çift çizgi", "Gold double line");
    public static string FrameRounded => L("Yuvarlak köşeler", "Rounded corners");
    public static string FrameCinema => L("Sinema bantları", "Cinema bars");
    public static string FrameGeometric => L("Geometrik desen", "Geometric pattern");
    public static string FrameCorners => L("Köşe süsü", "Corner ornaments");
    public static string FrameVignette => L("Yumuşak gölge", "Soft vignette");
    public static string FrameNeon => L("Neon", "Neon");
    public static string SubscribeStyleButton => L("Buton + tıklama", "Button + click");
    public static string SubscribeStyleBell => L("Buton + zil", "Button + bell");
    public static string SubscribeStylePlain => L("Sade yazı", "Plain text");
    public static string SubscribeStyleBadge => L("Rozet", "Badge");
    public static string AnimSubscribe => L("ABONE OL", "SUBSCRIBE");
    public static string AnimSubscribed => L("ABONE OLUNDU ✓", "SUBSCRIBED ✓");
    public static string AnimDontForget => L("Abone olmayı unutma!", "Don't forget to subscribe!");
    public static string AnimBadgeLine1 => L("ABONE", "SUB");
    public static string AnimBadgeLine2 => L("OL", "SCRIBE");

    public static string AppName => L("HookCut", "HookCut");

    // Adımlar
    public static string StepClip => L("Kesit", "Clip");
    public static string StepFrame => L("Kadraj", "Framing");
    public static string StepText => L("Metin", "Text");

    // Üst menü
    public static string MenuOpenFolder => L("Klasör aç", "Open folder");
    public static string MenuGemini => L("AI talimatları", "AI prompts");
    public static string MenuCopyGeminiPrompt => L("AI talimatını kopyala", "Copy AI prompt");
    public static string MenuCopySuggestionQuestion => L("Kesit önerisi iste", "Ask for clip suggestions");
    public static string MenuSettings => L("Ayarlar", "Settings");
    public static string MenuAbout => L("Hakkında", "About");
    public static string AboutGitHub => L("GitHub sayfası", "GitHub page");

    // Araç kontrolü
    public static string ToolsMissingTitle => L("Bazı araçlar eksik", "Some tools are missing");
    public static string ToolsMissingBody => L("HookCut'ın video indirip düzenleyebilmesi için birkaç ücretsiz yardımcı araç gerekiyor. " +
        "Bunları resmi sitelerinden indirip kendi klasörüne kuracağım; bilgisayarına başka bir şey kurulmaz.", "HookCut needs a few free helper tools to download and edit videos. I will download them from their official sites into my own folder; nothing else gets installed on your computer.");
    public static string ToolsInstallButton => L("Araçları indir (yaklaşık {0} MB)", "Download tools (about {0} MB)");
    public static string ToolsOpenFolder => L("Araç klasörünü aç", "Open tools folder");
    public static string ToolsRecheck => L("Tekrar kontrol et", "Check again");
    public static string ToolDownloadProgress => L("{0} indiriliyor... %{1} ({2}/{3})", "Downloading {0}... {1}% ({2}/{3})");
    public static string ToolInstalling => L("{0} kuruluyor...", "Installing {0}...");
    public static string ToolInstallFailed => L("{0} indirilemedi. İnternet bağlantını kontrol edip tekrar dene. Sorun sürerse \"Ayrıntıları göster\"e bak.", "{0} could not be downloaded. Check your internet connection and try again. If it keeps failing, see \"Show details\".");
    public static string ToolsInstalled => L("Araçlar hazır. Başlayabilirsin!", "Tools are ready. Let\'s start!");
    public static string ToolsUpdated => L("Araçlar güncellendi.", "Tools updated.");
    public static string ToolYtDlpMissing => L("yt-dlp bulunamadı (videoları indirmek için gerekli).", "yt-dlp not found (needed to download videos).");
    public static string ToolFfmpegMissing => L("ffmpeg bulunamadı (videoyu kesmek ve dikey hale getirmek için gerekli).", "ffmpeg not found (needed to cut videos and make them vertical).");
    public static string ToolFfprobeMissing => L("ffprobe bulunamadı (video bilgilerini okumak için gerekli, ffmpeg ile birlikte gelir).", "ffprobe not found (needed to read video info, comes with ffmpeg).");
    public static string ToolDenoMissing => L("deno bulunamadı (YouTube'dan indirme yapabilmek için yt-dlp'nin ihtiyacı var).", "deno not found (yt-dlp needs it to download from YouTube).");

    // Adım 1
    public static string Step1Title => L("YouTube linkini ve kesit aralığını gir", "Enter the YouTube link and the clip range");
    public static string Step1LocalTitle => L("Kesit aralığını gir", "Enter the clip range");
    public static string LinkLabel => L("YouTube linki", "YouTube link");
    public static string StartLabel => L("Başlangıç", "Start");
    public static string EndLabel => L("Bitiş", "End");
    public static string TimeHint => L("Örnek: 13:39  ya da  13:39-14:39 yapıştır", "Example: 13:39  or paste  13:39-14:39");
    public static string DownloadButton => L("İndir", "Download");
    public static string LinkInvalid => L("Bu bir YouTube linkine benzemiyor.", "This doesn\'t look like a YouTube link.");
    public static string TimeInvalid => L("Zamanı anlayamadım. Örnek: 13:39 ya da 1:02:10", "I couldn\'t read that time. Example: 13:39 or 1:02:10");
    public static string EndBeforeStart => L("Bitiş, başlangıçtan sonra olmalı.", "End must be after start.");
    public static string ResumeText => L("Yarım kalan bir kesit var: {0}", "You have an unfinished clip: {0}");
    public static string ResumeButton => L("Devam et", "Continue");
    public static string ResumeDismiss => L("Kapat", "Dismiss");

    public static string PickLocalVideo => L("ya da bilgisayardan video seç", "or pick a video from your computer");
    public static string LocalVideoLabel => L("Bilgisayardaki video", "Video on your computer");
    public static string LocalVideoChange => L("Başka video seç", "Pick another video");
    public static string LocalVideoRemove => L("YouTube linkine dön", "Back to YouTube link");
    public static string LocalVideoPickTitle => L("Kesit alınacak videoyu seç", "Pick the video to clip");
    public static string LocalVideoFilter => L("Videolar|*.mp4;*.mov;*.mkv;*.avi;*.webm;*.m4v;*.wmv;*.mts;*.m2ts;*.3gp|Tüm dosyalar|*.*", "Videos|*.mp4;*.mov;*.mkv;*.avi;*.webm;*.m4v;*.wmv;*.mts;*.m2ts;*.3gp|All files|*.*");
    public static string LocalTimeHint => L("Boş bırakırsan videonun tamamı alınır. Örnek: 13:39  ya da  13:39-14:39 yapıştır", "Leave empty to use the whole video. Example: 13:39  or paste  13:39-14:39");
    public static string LocalVideoMissing => L("Seçilen video bulunamadı. Taşınmış ya da silinmiş olabilir; tekrar seç.", "The selected video was not found. It may have been moved or deleted; pick it again.");
    public static string CutButton => L("Kesiti al", "Take clip");

    // İndirme
    public static string DownloadPreparing => L("Video bilgileri alınıyor...", "Getting video info...");
    public static string DownloadProgress => L("Video indiriliyor... %{0}", "Downloading video... {0}%");
    public static string DownloadFailed => L("Video indirilemedi. Link doğru mu? İnternet bağlantını kontrol et. Sorun sürerse Ayarlar → Araçları güncelle.", "The video could not be downloaded. Is the link correct? Check your internet connection. If it keeps failing, use Settings → Update tools.");
    public static string DownloadUnavailable => L("Bu video açılamıyor (gizli ya da kaldırılmış olabilir). Linki kontrol et.", "This video can\'t be opened (it may be private or removed). Check the link.");
    public static string DownloadBlocked => L("YouTube indirmeye izin vermedi. Biraz bekleyip tekrar dene. Sorun sürerse Ayarlar → Araçları güncelle.", "YouTube didn\'t allow the download. Wait a bit and try again. If it keeps failing, use Settings → Update tools.");
    public static string DownloadNoInternet => L("YouTube'a bağlanılamadı. İnternet bağlantını kontrol edip tekrar dene.", "Couldn\'t connect to YouTube. Check your internet connection and try again.");
    public static string DownloadCanceled => L("İndirme iptal edildi.", "Download canceled.");

    // Bilgisayardan kesim
    public static string LocalProbing => L("Video okunuyor...", "Reading video...");
    public static string LocalCutProgress => L("Kesit alınıyor... %{0}", "Taking clip... {0}%");
    public static string LocalCutFailed => L("Videodan kesit alınamadı. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.", "Couldn\'t take a clip from this video. The file may be damaged or in an unsupported format.");
    public static string LocalCutCanceled => L("Kesit alma iptal edildi.", "Clipping canceled.");
    public static string LocalStartAfterEnd => L("Başlangıç, videonun sonundan sonra. Bu video {0} uzunluğunda.", "Start is after the end of the video. This video is {0} long.");

    // Kesit önizlemesi (Adım 1)
    public static string PreviewAudioLoading => L("Önizleme için ses alınıyor... %{0}", "Loading audio for preview... {0}%");
    public static string PreviewAudioFailed => L("Önizleme yüklenemedi. Kesiti yine de indirebilirsin.", "Preview couldn\'t be loaded. You can still download the clip.");
    public static string PreviewRetry => L("Tekrar dene", "Try again");
    public static string PreviewAudioOnly => L("Yalnızca ses önizlemesi", "Audio-only preview");
    public static string PreviewPlay => L("▶ Oynat", "▶ Play");
    public static string PreviewPause => L("❚❚ Durdur", "❚❚ Pause");
    public static string PreviewPlayStart => L("▶ Başlangıcı dinle", "▶ Hear start");
    public static string PreviewPlayEnd => L("▶ Bitişi dinle", "▶ Hear end");
    public static string PreviewSetStart => L("Başlangıç burası", "Start here");
    public static string PreviewSetEnd => L("Bitiş burası", "End here");
    public static string PreviewHint => L("−/+ ile saniye saniye ayarla (klavyede ↑/↓, Shift ile 5 sn). Her değişiklikte o kısım çalar.", "Use −/+ to adjust second by second (↑/↓ on the keyboard, Shift for 5 s). Each change plays that part.");
    public static string Minus => L("−", "−");
    public static string Plus => L("+", "+");

    // Adım 2
    public static string Step2Title => L("Konuşmacıyı kadraja al", "Frame the speaker");
    public static string Step2Hint => L("Kaydırıcıyla ya da soldaki resme tıklayarak kadrajı konuşmacının üstüne getir.", "Move the frame over the speaker with the slider or by clicking the picture on the left.");
    public static string Step2RememberedHint => L("Kadraj, bu videodaki önceki kesitine göre ayarlandı. Gerekirse kaydırıcıyla ya da resme tıklayarak düzelt.", "The frame was set from your previous clip of this video. Adjust with the slider or by clicking the picture if needed.");
    public static string PreviewLoading => L("Önizleme hazırlanıyor...", "Preparing preview...");
    public static string HorizontalLabel => L("Yatay kesit", "Horizontal clip");
    public static string VerticalLabel => L("Shorts görünümü", "Shorts view");
    public static string BackButton => L("← Geri", "← Back");
    public static string BackDeleteQuestion => L("Kesit girişine geri dönülüyor. İndirilen kesit ({0}) silinsin mi?\n\n" +
        "Evet: kesit silinir.  Hayır: kesit klasörde kalır.  İptal: bu ekranda kal.", "Going back to clip entry. Delete the downloaded clip ({0})?\n\nYes: the clip is deleted.  No: the clip stays in the folder.  Cancel: stay on this screen.");
    public static string RenderButton => L("Dikey videoyu oluştur", "Create vertical video");
    public static string RenderProgress => L("Dikey video oluşturuluyor... %{0}", "Creating vertical video... {0}%");
    public static string RenderFailed => L("Dikey video oluşturulamadı. Ayrıntıları göster'e basıp kayda bakabilirsin.", "The vertical video couldn\'t be created. Press Show details to see the log.");
    public static string RenderCanceled => L("Dikey video oluşturma iptal edildi.", "Creating the vertical video was canceled.");
    public static string RenderOverwriteQuestion => L("Bu kesitin dikey videosu zaten var. Yenisiyle değiştirilsin mi?", "This clip already has a vertical video. Replace it with the new one?");
    public static string PreviewFailed => L("Videodan önizleme karesi alınamadı. Dosya bozuk olabilir.", "Couldn\'t get a preview frame from the video. The file may be damaged.");
    public static string ProbeFailed => L("Video dosyası okunamadı. Dosya bozuk ya da yarım inmiş olabilir.", "The video file couldn\'t be read. It may be damaged or partly downloaded.");

    // Altyazı: yazıya dökme ve model
    public static string ModelDownloading => L("Konuşma tanıma modeli indiriliyor... %{0}", "Downloading speech recognition model... {0}%");
    public static string ModelDownloadFailed => L("Konuşma tanıma modeli indirilemedi. İnternet bağlantını kontrol edip tekrar dene.", "The speech recognition model couldn\'t be downloaded. Check your internet connection and try again.");
    public static string ModelQuestion => L("Altyazı için konuşma tanıma modeli gerekiyor (yaklaşık {0} MB). Yalnızca bir kez indirilir, internet olmadan da çalışır." +
        "\n\nŞimdi indirilsin mi?", "Subtitles need a speech recognition model (about {0} MB). It is downloaded only once and then works offline.\n\nDownload it now?");
    public static string TranscribePreparing => L("Ses hazırlanıyor...", "Preparing audio...");
    public static string Transcribing => L("Konuşma yazıya dökülüyor... %{0}", "Transcribing speech... {0}%");
    public static string TranscribeFailed => L("Konuşma yazıya dökülemedi. Tekrar dene; sorun sürerse \"Ayrıntıları göster\"e bak.", "The speech couldn\'t be transcribed. Try again; if it keeps failing, see \"Show details\".");
    public static string TranscribeNoSpeech => L("Bu kesitte konuşma bulunamadı.", "No speech was found in this clip.");
    public static string TranscribeCanceled => L("Yazıya dökme iptal edildi.", "Transcription canceled.");
    public static string TermsSaveFailed => L("Terim/düzeltme listesi kaydedilemedi.", "The term/correction list couldn\'t be saved.");

    // Adım 3: Görünüm (altyazı)
    public static string StepLook => L("Görünüm", "Look");
    public static string ContinueButton => L("Devam →", "Continue →");
    public static string LookTitle => L("Altyazı ve görünüm", "Subtitles and look");
    public static string SubtitlesEnable => L("Altyazı ekle", "Add subtitles");
    public static string TranscribeButton => L("Konuşmayı yazıya dök", "Transcribe speech");
    public static string TranscribeHint => L("Konuşmacının söyledikleri otomatik yazıya dökülür, sonra satırları kolayca düzeltebilirsin. " +
        "İlk seferde konuşma tanıma modeli indirilir (yaklaşık {0} MB).", "What the speaker says is transcribed automatically, then you can easily fix the lines. The first time, the speech recognition model is downloaded (about {0} MB).");
    public static string TabLines => L("Satırlar", "Lines");
    public static string TabStyle => L("Yazı stili", "Text style");
    public static string TabTerms => L("Terimler", "Terms");
    public static string LinesHint => L("Satıra tıklayınca önizlemede görünür. Kelimeye tıklarsan vurgulanır (renkli ve büyük).", "Click a line to see it in the preview. Click a word to highlight it (colored and larger).");
    public static string Retranscribe => L("Yeniden yazıya dök", "Transcribe again");
    public static string RetranscribeQuestion => L("Yeniden yazıya dökülünce satırlarda yaptığın değişiklikler kaybolur. Devam edilsin mi?", "Transcribing again will lose the changes you made to the lines. Continue?");
    public static string LineHide => L("Gizle", "Hide");
    public static string LineArabic => L("Arapça", "Arabic");
    public static string ArabicPlaceholder => L("Arapça metni buraya yapıştır (ör. ayet, hadis)", "Paste the Arabic text here (e.g. verse, hadith)");
    public static string MeaningPlaceholder => L("Meal / Türkçesi (isteğe bağlı)", "Translation (optional)");
    public static string CorrectionSuggestion => L("“{0}” yerine hep “{1}” yazılsın", "Always write “{1}” instead of “{0}”");
    public static string CorrectionAdded => L("Düzeltme listeye eklendi; bundan sonra otomatik düzeltilecek.", "Correction added to the list; it will be fixed automatically from now on.");
    public static string StylePreset => L("Hazır stil", "Preset");
    public static string StyleFont => L("Yazı tipi", "Font");
    public static string StyleSize => L("Boyut", "Size");
    public static string StylePosition => L("Yükseklik", "Height");
    public static string StyleColor => L("Vurgu rengi", "Highlight color");
    public static string StyleHighlightWord => L("O an söylenen kelimeyi renklendir", "Color the word being spoken");
    public static string StyleUppercase => L("BÜYÜK HARF", "UPPERCASE");
    public static string StyleBox => L("Arkasına koyu kutu", "Dark box behind");
    public static string StyleRemembered => L("Seçtiğin stil hatırlanır; sonraki videolarda da aynısı gelir.", "Your style is remembered; the next videos get the same one.");
    public static string TermsTitle => L("Terim ekle", "Add term");
    public static string TermsHint => L("Doğru yazılmasını istediğin kelimeler (isimler, dini terimler). Bir sonraki yazıya dökmede kullanılır.", "Words you want spelled correctly (names, religious terms). Used in the next transcription.");
    public static string AddButton => L("Ekle", "Add");
    public static string CorrectionTitle => L("Düzeltme ekle", "Add correction");
    public static string CorrectionWrong => L("Yanlış yazılan", "Written wrong");
    public static string CorrectionRight => L("Doğrusu", "Correct");
    public static string CorrectionHint => L("Hep yanlış çıkan bir kelime için. Bu altyazıya da hemen uygulanır.", "For a word that always comes out wrong. Also applied to these subtitles right away.");
    public static string OpenTermsFile => L("Terim listesini aç", "Open term list");
    public static string OpenCorrectionsFile => L("Düzeltme listesini aç", "Open correction list");
    public static string TermAdded => L("Terim eklendi.", "Term added.");
    public static string PreviewMoment => L("Önizleme anı", "Preview moment");
    public static string NoSubtitleLines => L("Gösterilecek altyazı satırı yok; video altyazısız oluşturulacak.", "There are no subtitle lines to show; the video will be created without subtitles.");

    public static string PlaybackPreviewFailed => L("Oynatma önizlemesi hazırlanamadı.", "The playback preview couldn\'t be prepared.");

    // Görünüm: logo, çerçeve, abone ol, oynatma
    public static string TabSubtitles => L("Altyazı", "Subtitles");
    public static string TabLogo => L("Logo", "Logo");
    public static string TabFrame => L("Çerçeve", "Frame");
    public static string TabSubscribe => L("Abone ol", "Subscribe");
    public static string PositionTopLeft => L("Sol üst", "Top left");
    public static string PositionTopCenter => L("Orta üst", "Top center");
    public static string PositionTopRight => L("Sağ üst", "Top right");
    public static string PositionCenter => L("Orta", "Center");
    public static string PositionBottomLeft => L("Sol alt", "Bottom left");
    public static string PositionBottomCenter => L("Orta alt", "Bottom center");
    public static string PositionBottomRight => L("Sağ alt", "Bottom right");
    public static string LayerPosition => L("Konum", "Position");
    public static string LayerSize => L("Boyut", "Size");
    public static string LogoEnable => L("Logo ekle", "Add logo");
    public static string LogoPick => L("Logo seç...", "Pick logo...");
    public static string LogoChange => L("Başka logo seç...", "Pick another logo...");
    public static string LogoPickTitle => L("Logo ya da resim seç", "Pick a logo or image");
    public static string LogoHint => L("İpucu: arka planı şeffaf bir PNG kullan. Şeffaf olmayan resim videoda beyaz/renkli bir kutu gibi görünür.", "Tip: use a PNG with a transparent background. A non-transparent image looks like a white/colored box on the video.");
    public static string LogoNotTransparent => L("Bu resmin arka planı şeffaf değil, videoda kutu gibi görünecek. Arka planı şeffaf (PNG) bir logo kullanman önerilir.", "This image doesn\'t have a transparent background, so it will look like a box on the video. A logo with a transparent background (PNG) is recommended.");
    public static string LogoOpacity => L("Saydamlık", "Opacity");
    public static string LogoFailed => L("Resim eklenemedi. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.", "The image couldn\'t be added. The file may be damaged or in an unsupported format.");
    public static string ImageFilter => L("Resimler|*.png;*.jpg;*.jpeg;*.webp;*.bmp|Tüm dosyalar|*.*", "Images|*.png;*.jpg;*.jpeg;*.webp;*.bmp|All files|*.*");
    public static string FrameEnable => L("Çerçeve ekle", "Add frame");
    public static string FrameCustom => L("Kendi çerçevem...", "My own frame...");
    public static string FramePickTitle => L("Çerçeve resmi seç (1080x1920, ortası şeffaf PNG)", "Pick a frame image (1080x1920, PNG with a transparent center)");
    public static string FrameHint => L("Kendi çerçeveni kullanacaksan: 1080x1920 boyutunda, ortası şeffaf bir PNG.", "For your own frame: a 1080x1920 PNG with a transparent center.");
    public static string SubscribeEnable => L("Abone ol animasyonu ekle", "Add subscribe animation");
    public static string SubscribeWhen => L("Ne zaman görünsün", "When to show");
    public static string SubscribeAtStart => L("Başta", "At the start");
    public static string SubscribeAtEnd => L("Sonda", "At the end");
    public static string SubscribeBoth => L("Başta ve sonda", "Start and end");
    public static string SubscribeShow => L("Önizlemede göster", "Show in preview");
    public static string SubscribeHint => L("Animasyon 3 saniye sürer. Görmek için \"Önizlemede göster\" ya da \"Oynat\".", "The animation lasts 3 seconds. To see it, use \"Show in preview\" or \"Play\".");
    public static string PlayPreview => L("▶ Oynat", "▶ Play");
    public static string StopPreview => L("■ Durdur", "■ Stop");
    public static string PlaybackPreparing => L("Önizleme hazırlanıyor...", "Preparing preview...");

    // Ayarlar: dil, model, hakkında
    public static string SettingsLanguage => L("Konuşma dili (altyazı)", "Speech language (subtitles)");
    public static string SettingsLanguageHint => L("Konuşmacının dili. Genelde Türkçe; tamamen Arapça bir kayıt için Arapça seç.", "The language the speaker talks in. Usually Turkish; pick Arabic for a fully Arabic recording.");
    public static string LanguageTurkish => L("Türkçe", "Turkish");
    public static string LanguageArabic => L("Arapça", "Arabic");
    public static string LanguageEnglish => L("İngilizce", "English");
    public static string LanguageAuto => L("Otomatik algıla", "Detect automatically");
    public static string SettingsModel => L("Konuşma tanıma modeli (altyazı için)", "Speech recognition model (for subtitles)");
    public static string SettingsModelInstalled => L("Kurulu ✓ — altyazı internetsiz çalışır.", "Installed ✓ — subtitles work offline.");
    public static string SettingsModelMissing => L("Kurulu değil. İlk altyazıda indirilir ya da şimdi indirebilirsin.", "Not installed. It is downloaded with the first subtitles, or you can download it now.");
    public static string SettingsModelDownload => L("Şimdi indir ({0} MB)", "Download now ({0} MB)");
    public static string ModelInstalled => L("Konuşma tanıma modeli kuruldu.", "Speech recognition model installed.");
    public static string AboutButton => L("Hakkında ve lisanslar", "About and licenses");
    public static string FinishWithoutText => L("Metinsiz bitir →", "Finish without text →");
    public static string FinishWithoutTextHint => L("AI metni olmadan bitir; klasör kod adıyla kalır.", "Finish without the AI text; the folder keeps its code name.");

    public static string AboutVersion => L("Sürüm {0}", "Version {0}");
    public static string AboutUsageNote => L("HookCut'ı kendi videoların ya da kullanma iznin olan içerikler için kullan. Başkasına ait videoları indirmek ve " +
        "yayımlamak YouTube kurallarına ve telif haklarına aykırı olabilir.", "Use HookCut for your own videos or content you have permission to use. Downloading and publishing other people\'s videos may violate YouTube\'s rules and copyright.");
    public static string AboutLicensesTitle => L("Kullanılan ücretsiz yazılımlar ve lisansları", "Free software used and their licenses");
    public static string AboutLicenses => L("• ffmpeg / ffprobe — GPL (BtbN derlemesi, ilk açılışta resmi GitHub sayfasından indirilir)\n" +
        "• yt-dlp — Unlicense (kamu malı)\n" +
        "• Deno — MIT\n" +
        "• whisper.cpp ve Whisper.net — MIT\n" +
        "• Whisper large-v3-turbo modeli (OpenAI) — MIT\n" +
        "• Yazı tipleri: Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri — SIL Open Font License 1.1\n" +
        "• Microsoft Visual C++ çalışma zamanı — Microsoft'un dağıtılabilir bileşeni\n" +
        "• .NET, WPF — MIT\n" +
        "• CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT\n" +
        "• CliWrap — MIT\n\n" +
        "Çerçeveler ve abone ol animasyonları uygulamanın kendisi tarafından çizilir.", "• ffmpeg / ffprobe — GPL (BtbN build, downloaded from the official GitHub page on first start)\n• yt-dlp — Unlicense (public domain)\n• Deno — MIT\n• whisper.cpp and Whisper.net — MIT\n• Whisper large-v3-turbo model (OpenAI) — MIT\n• Fonts: Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri — SIL Open Font License 1.1\n• Microsoft Visual C++ runtime — Microsoft redistributable component\n• .NET, WPF — MIT\n• CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT\n• CliWrap — MIT\n\nFrames and subscribe animations are drawn by the app itself.");

    // Adım 3
    public static string Step3Title => L("AI metnini yapıştır", "Paste the AI text");
    public static string CopyMinutesButton => L("Dakikaları kopyala", "Copy minutes");
    public static string PasteButton => L("Panodan yapıştır", "Paste from clipboard");
    public static string GeminiTextPlaceholder => L("Yapay zekânın (ChatGPT, Gemini vb.) cevabını buraya yapıştır", "Paste the AI\'s answer (ChatGPT, Gemini, etc.) here");
    public static string SaveButton => L("Kaydet", "Save");
    public static string BackToFrameButton => L("← Kadrajı değiştir", "← Change framing");
    public static string NewNamePreview => L("Yeni ad: {0}", "New name: {0}");
    public static string GeminiNotRecognized => L("Bu, AI talimatıyla alınmış bir cevaba benzemiyor. \"Başlık Önerileri\" ve \"Dosya Adı\" başlıkları bulunamadı.", "This doesn\'t look like an answer to the AI prompt. The \"Başlık Önerileri\" and \"Dosya Adı\" headings were not found.");
    public static string GeminiFileNameMissing => L("\"Dosya Adı\" başlığının altında bir ad bulunamadı.", "No name was found under the \"Dosya Adı\" heading.");
    public static string GeminiOtherClipWarning => L("Dikkat: Bu metin başka bir kesite ait olabilir (ad {0} ile başlıyor, bu kesit {1}).", "Note: this text may belong to another clip (the name starts with {0}, this clip is {1}).");
    public static string TxtOverwriteQuestion => L("\"{0}\" zaten var. Yeni metinle değiştirilsin mi?", "\"{0}\" already exists. Replace it with the new text?");
    public static string RenameFailed => L("Metin kaydedildi ama video dosyaları ya da klasör yeniden adlandırılamadı. " +
        "Video başka bir programda açık olabilir; kapatıp tekrar \"Kaydet\"e bas.", "The text was saved, but the video files or the folder couldn\'t be renamed. A video may be open in another program; close it and press \"Save\" again.");
    public static string TargetFileExists => L("Metin kaydedildi ama \"{0}\" adında bir dosya zaten olduğu için videolar yeniden adlandırılmadı.", "The text was saved, but the videos weren\'t renamed because a file named \"{0}\" already exists.");
    public static string SaveFailed => L("Metin kaydedilemedi. Klasöre yazma izni olmayabilir.", "The text couldn\'t be saved. There may be no permission to write to the folder.");

    // Bitti
    public static string DoneNewClip => L("Yeni kesit", "New clip");
    public static string DoneSameVideo => L("Aynı videodan yeni kesit", "New clip from the same video");
    public static string DoneOpenFolder => L("Klasörü aç", "Open folder");
    private static readonly string[] CongratsTr =
    [
        "Bir Shorts daha hazır!",
        "Temiz iş. Sıradaki kesit hangisi?",
        "Harika, bu da tamam.",
        "Kesit hazır, eline sağlık!",
        "Bir tane daha bitti. Devam mı?",
        "Güzel oldu. Yükleme zamanı!",
    ];

    // Genel
    public static string Cancel => L("İptal", "Cancel");
    public static string ShowDetails => L("Ayrıntıları göster", "Show details");
    public static string Close => L("Kapat", "Close");
    public static string Copied => L("Kopyalandı.", "Copied.");
    public static string GeminiPromptCopied => L("Kopyalandı. Kullandığın yapay zekâda (ChatGPT, Gemini vb.) yeni bir sohbete ya da özel talimatlara yapıştır.", "Copied. Paste it into a new chat or the custom instructions of your AI (ChatGPT, Gemini, etc.).");
    public static string ClipboardEmpty => L("Panoda metin yok. Önce yapay zekânın cevabını kopyala.", "The clipboard has no text. Copy the AI\'s answer first.");
    public static string ClipboardFailed => L("Panoya erişilemedi. Bir saniye sonra tekrar dene.", "Couldn\'t access the clipboard. Try again in a second.");
    public static string UnexpectedError => L("Beklenmeyen bir sorun oluştu. Ayrıntıları göster'e basıp kayda bakabilirsin.", "Something unexpected went wrong. Press Show details to see the log.");
    public static string ExitWhileBusyQuestion => L("Bir işlem sürüyor. İptal edip çıkılsın mı?", "A task is running. Cancel it and quit?");
    public static string LoadFolderTitle => L("Kesit klasörünü seç", "Pick a clip folder");
    public static string LoadFolderNoVideo => L("Bu klasörde yatay bir kesit videosu (.mp4) bulunamadı.", "No horizontal clip video (.mp4) was found in this folder.");
    public static string LoadFolderManyVideos => L("Bu klasörde birden fazla yatay video var. Hangisinin kesit olduğunu anlayamadım.", "This folder has more than one horizontal video. I couldn\'t tell which one is the clip.");
    public static string LoadFolderFailed => L("Klasör açılamadı.", "The folder couldn\'t be opened.");

    // Ayarlar
    public static string SettingsTitle => L("Ayarlar", "Settings");
    public static string SettingsOutputRoot => L("Kayıt klasörü", "Save folder");
    public static string SettingsChange => L("Değiştir...", "Change...");
    public static string SettingsResetDefault => L("Varsayılana dön", "Reset to default");
    public static string SettingsZoom => L("Yakınlık", "Zoom");
    public static string SettingsZoomHint => L("Konuşmacının dikey videoda ne kadar büyük görüneceği. Varsayılan: 1400", "How large the speaker appears in the vertical video. Default: 1400");
    public static string SettingsFixedTags => L("Sabit etiketler", "Fixed tags");
    public static string SettingsFixedTagsHint => L("Her videoda kullandığın etiketler. Örnek: #kanaladi #konu", "Tags you use on every video. Example: #channelname #topic");
    public static string SettingsUpdateTools => L("Araçları güncelle", "Update tools");
    public static string SettingsUpdateToolsHint => L("YouTube'dan indirme bozulursa buna bas: yt-dlp ve deno'nun en yeni sürümü indirilir (yaklaşık {0} MB).", "Press this if downloading from YouTube breaks: the latest yt-dlp and deno are downloaded (about {0} MB).");
    public static string SettingsOpenLogs => L("Kayıt (log) klasörünü aç", "Open log folder");
    public static string SettingsSave => L("Kaydet", "Save");
    public static string SettingsCancel => L("Vazgeç", "Cancel");

    private static readonly string[] CongratsEn =
    [
        "Another Short is ready!",
        "Clean work. Which clip is next?",
        "Great, this one is done.",
        "Clip ready, well done!",
        "One more done. Keep going?",
        "Looks good. Time to upload!",
    ];

    public static string[] Congrats => Language == UiLanguage.English ? CongratsEn : CongratsTr;
}

public enum UiLanguage { Turkish, English }
