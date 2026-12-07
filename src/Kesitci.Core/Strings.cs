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

    // ---- Harici altyazı (Faz 12) ----
    public static string SubtitlesOr => L("Ya da hazır bir altyazı kullan:", "Or use existing subtitles:");
    public static string SubtitlesFromFile => L("Altyazı dosyası yükle", "Load subtitle file");
    public static string SubtitlesFromYoutube => L("YouTube'daki altyazıyı al", "Get YouTube subtitles");
    public static string SubtitlePickTitle => L("Altyazı dosyası seç", "Choose a subtitle file");
    public static string SubtitleFileFilter => L("Altyazı dosyaları (*.srt, *.vtt, *.ass)|*.srt;*.vtt;*.ass;*.ssa", "Subtitle files (*.srt, *.vtt, *.ass)|*.srt;*.vtt;*.ass;*.ssa");
    public static string SubtitleReplaceQuestion => L("Mevcut altyazı satırlarının yerine yenisi gelsin mi? Satırlarda yaptığın düzeltmeler kaybolur.",
        "Replace the current subtitle lines? Your edits to them will be lost.");
    public static string SubtitleImportFailed => L("Altyazı dosyası okunamadı. Bir .srt, .vtt ya da .ass dosyası seçtiğinden emin ol.",
        "Could not read the subtitle file. Make sure it is an .srt, .vtt or .ass file.");
    public static string SubtitleImportEmpty => L("Bu altyazıda kesitin aralığına düşen satır bulunamadı. Doğru video ya da dosya mı?",
        "No subtitle lines fall inside this clip. Is it the right video or file?");
    public static string SubtitleImported => L("Altyazı yüklendi: {0} satır. Kelime zamanları tahminidir; gerekirse satırları düzelt.",
        "Subtitles loaded: {0} lines. Word timings are estimated; fix lines if needed.");
    public static string SubtitleImportedTimed => L("Altyazı yüklendi: {0} satır. Gerekirse satırları düzelt.", "Subtitles loaded: {0} lines. Fix lines if needed.");
    public static string SubtitleImportedTrimmed => L("Dosya videonun tamamına ait; kesitin aralığı alındı.", "The file covers the whole video; only this clip's part was used.");
    public static string YoutubeSubsDownloading => L("YouTube altyazısı indiriliyor...", "Downloading YouTube subtitles...");
    public static string YoutubeNoManualSubs => L("Bu videoda kanalın yüklediği altyazı yok. YouTube'un otomatik altyazısı alınsın mı?\n\nOtomatik altyazı dini terimlerde hatalı olabilir; \"Yazıya dök\" genelde daha doğru sonuç verir.",
        "This video has no uploaded subtitles. Use YouTube's automatic captions?\n\nAutomatic captions may get religious terms wrong; \"Transcribe\" is usually more accurate.");
    public static string YoutubeNoSubs => L("Bu videoda bu dilde altyazı bulunamadı. \"Yazıya dök\" ile altyazı oluşturabilirsin.",
        "No subtitles in this language for this video. Use \"Transcribe\" to create them.");
    public static string YoutubeAutoImported => L("YouTube'un otomatik altyazısı yüklendi: {0} satır. Dini terimleri kontrol et.",
        "YouTube's automatic captions loaded: {0} lines. Check religious terms.");
    public static string SubtitlesFromFileShort => L("Dosyadan yükle", "Load file");
    public static string SubtitlesFromYoutubeShort => L("YouTube'dan al", "From YouTube");

    // ---- Giriş / çıkış (Faz 11) ----
    public static string TabTransitions => L("Giriş/çıkış", "Intro/outro");
    public static string TransIntro => L("Giriş", "Intro");
    public static string TransOutro => L("Çıkış", "Outro");
    public static string TransDuration => L("Süre", "Duration");
    public static string TransPlayIntro => L("▶ Girişi oynat", "▶ Play intro");
    public static string TransPlayOutro => L("▶ Çıkışı oynat", "▶ Play outro");
    public static string TransRuleShort => L("Girişi kısa tut: Shorts'ta izleyici ilk saniyede karar verir. Girişte 0,5 sn çoğu zaman yeter; çıkış daha uzun olabilir.",
        "Keep the intro short: Shorts viewers decide in the first second. 0.5 s is usually enough; the outro can be longer.");
    public static string TransRuleLoop => L("Döngüyü düşün: Shorts bitince başa sarar. Çıkışta kararma seçtiysen girişte de kararma seç; tekrar başlarken geçiş doğal görünür.",
        "Think of the loop: Shorts restart when they end. If the outro fades to black, fade in from black too so the loop feels natural.");
    public static string TransRuleMatch => L("Yazıyla eşleştir: sinema bantları \"Sinema jeneriği\" yazısıyla, siyah-beyaz \"Yer / tarih damgası\" ile çok iyi gider.",
        "Match your text: cinema bars pair well with \"Cinema title\", black and white with \"Place / date stamp\".");
    public static string TransAudioNote => L("Ses de görüntüyle birlikte yumuşakça açılıp kapanır. Seçim bir sonraki videoda da hazır gelir.",
        "Audio fades together with the picture. Your choice is remembered for the next video.");

    public static string TransNone => L("Yok", "None");
    public static string TransNoneDesc => L("Video doğrudan başlar ve biter.", "The video starts and ends without an effect.");
    public static string TransNoneTip => L("Kanca cümlesi ilk karede başlıyorsa efektsiz başlamak da güçlü bir seçimdir.",
        "If your hook starts on the very first frame, starting without an effect is a strong choice too.");
    public static string TransDip => L("Siyahtan açılma / kararma", "Fade from / to black");
    public static string TransDipDesc => L("Klasik ve en güvenli seçim. Görüntü ve ses birlikte açılıp kapanır.", "Classic and safest. Picture and sound fade together.");
    public static string TransDipTip => L("Kararsız kaldığında bunu seç. Girişte 0,5 sn, çıkışta 1 sn iyi bir başlangıç.",
        "When unsure, pick this. 0.5 s in and 1 s out is a good start.");
    public static string TransBlur => L("Bulanıktan netleşme", "Blur to focus");
    public static string TransBlurDesc => L("Görüntü yumuşak bir bulanıklıktan netleşir; sonunda tersine dağılır.", "The picture comes into focus from a soft blur; at the end it dissolves back.");
    public static string TransBlurTip => L("Sakin, düşündürücü bir sözle başlayan kesitlerde çok yakışır.", "Suits clips that open with a calm, thoughtful line.");
    public static string TransPush => L("Yavaş yakınlaşma", "Slow push");
    public static string TransPushDesc => L("Görüntü biraz yakından başlar ve yerine oturur; çıkışta hafifçe yaklaşıp kararır.", "Starts slightly zoomed in and settles; at the end it pushes in and fades.");
    public static string TransPushTip => L("Güçlü bir kanca cümlesiyle başlayan kesitlere enerji katar.", "Adds energy to clips that open with a strong hook.");
    public static string TransFlash => L("Yumuşak ışık", "Soft light");
    public static string TransFlashDesc => L("Kısa ve yumuşak bir beyaz ışıkla açılır, beyaza söner.", "Opens from a soft white light and ends into white.");
    public static string TransFlashTip => L("Vurucu bir ayet ya da cümle için. Sık kullanma, etkisi azalır.", "For a striking verse or line. Don't overuse it.");
    public static string TransBars => L("Sinema bantları", "Cinema bars");
    public static string TransBarsDesc => L("Üstten ve alttan siyah bantlar perde gibi açılır, sonda kapanır.", "Black bars open like a curtain and close at the end.");
    public static string TransBarsTip => L("Hikâye anlatan kesitler için. \"Sinema jeneriği\" yazısıyla birlikte kullan; 1–1,5 sn ile daha güzel görünür.",
        "For storytelling clips. Pair with the \"Cinema title\" text; looks best at 1–1.5 s.");
    public static string TransLeak => L("Işık sızması", "Light leak");
    public static string TransLeakDesc => L("Eski film makinelerindeki gibi sıcak, turuncu bir ışık görüntünün üzerinden geçer.", "A warm, orange glow passes over the picture like old film.");
    public static string TransLeakTip => L("Duygusal anlatımlar, hatıralar ve sıcak sahneler için. 1–1,5 sn ile daha güzel görünür.",
        "For emotional stories, memories and warm scenes. Looks best at 1–1.5 s.");
    public static string TransMono => L("Siyah-beyazdan renge", "Black & white to color");
    public static string TransMonoDesc => L("Video siyah-beyaz başlar ve yavaşça renklenir; sonda renk çekilip kararır.", "Starts in black and white and slowly gains color; at the end the color drains away.");
    public static string TransMonoTip => L("Tarihî anlatımlar ve \"bir zamanlar\" diye başlayan kesitler için. \"Yer / tarih damgası\" ile eşleştir.",
        "For historical stories. Pair with the \"Place / date stamp\" text.");

    // ---- Yazı katmanı (Faz 10) ----
    public static string TabTexts => L("Ekran yazısı", "On-screen text");
    public static string TextsHint => L("Videoya altyazıdan bağımsız, animasyonlu yazı ekle. İpucu: bir videoda en fazla iki farklı animasyon kullan; tutarlılık daha şık görünür.",
        "Add animated text, separate from subtitles. Tip: use at most two different animations in one video; consistency looks more polished.");
    public static string TextAdd => L("+ Yazı ekle", "+ Add text");
    public static string TextRemove => L("Sil", "Delete");
    public static string TextEmpty => L("Henüz yazı yok. \"+ Yazı ekle\" ile önizlemenin şu anki saniyesine bir yazı ekle.", "No text yet. Use \"+ Add text\" to add one at the current preview moment.");
    public static string TextContent => L("Yazı", "Text");
    public static string TextContentHint => L("Yeni satır için Enter.", "Press Enter for a new line.");
    public static string TextSubContent => L("Alt satır", "Second line");
    public static string TextHighlightWord => L("Vurgulanacak kelime", "Word to highlight");
    public static string TextHighlightHint => L("Boş bırakırsan son kelime vurgulanır.", "Leave empty to highlight the last word.");
    public static string TextAnimationLabel => L("Animasyon", "Animation");
    public static string TextTipPrefix => L("İpucu: ", "Tip: ");
    public static string TextSpeedLabel => L("Hız", "Speed");
    public static string TextFont => L("Yazı tipi", "Font");
    public static string TextColor => L("Renk", "Color");
    public static string TextAccent => L("Vurgu rengi", "Accent color");
    public static string TextSizeLabel => L("Boyut", "Size");
    public static string TextHeight => L("Yükseklik (üst ↔ alt)", "Height (top ↔ bottom)");
    public static string TextStartLabel => L("Başlangıç", "Starts at");
    public static string TextStartHere => L("Önizleme anı", "Preview moment");
    public static string TextDurationLabel => L("Ekranda kalma süresi", "Time on screen");
    public static string TextShow => L("▶ Bu yazıyı oynat", "▶ Play this text");
    public static string TextSecondsFormat => L("{0:0.0} sn", "{0:0.0} s");
    public static string SpeedVerySlow => L("Çok yavaş", "Very slow");
    public static string SpeedSlow => L("Yavaş", "Slow");
    public static string SpeedNormal => L("Normal", "Normal");
    public static string SpeedFast => L("Hızlı", "Fast");
    public static string SpeedVeryFast => L("Çok hızlı", "Very fast");
    public static string TextColorWhite => L("Beyaz", "White");
    public static string TextColorCream => L("Krem", "Cream");
    public static string TextColorGold => L("Altın", "Gold");
    public static string TextColorYellow => L("Sarı", "Yellow");
    public static string TextColorRose => L("Gül", "Rose");
    public static string TextColorSky => L("Gök mavisi", "Sky blue");
    public static string TextColorBlack => L("Siyah", "Black");

    public static string AnimBlurIn => L("Netleşerek belirme", "Blur in");
    public static string AnimBlurInDesc => L("Bulanık ve saydamken yavaşça netleşir. Sakin ve sinematik.", "Fades in from soft focus. Calm and cinematic.");
    public static string AnimBlurInTip => L("Sakin, düşündüren cümleler için. Konuşmacı o cümleyi söylerken çıksın; ekranda en az 2–3 sn kalsın.",
        "For calm, thoughtful sentences. Show it while the speaker says it; keep it on screen at least 2–3 s.");
    public static string AnimBlurInSample => L("Kalbin huzuru zikirdedir", "Peace of heart is in remembrance");

    public static string AnimWordRise => L("Kelime kelime yükselme", "Word by word rise");
    public static string AnimWordRiseDesc => L("Kelimeler sırayla, hafifçe aşağıdan gelir.", "Words rise in one after another.");
    public static string AnimWordRiseTip => L("Konuşmayla birlikte akan cümleler için. 4–8 kelime ideal; uzun cümlede etkisi kaybolur.",
        "For sentences that flow with the speech. 4–8 words is ideal; long sentences lose the effect.");
    public static string AnimWordRiseSample => L("Tevhid bilmek değil, birlemektir", "Knowing is not enough, live it");

    public static string AnimMask => L("Perde açılışı", "Mask reveal");
    public static string AnimMaskDesc => L("Her satır görünmez bir çizginin arkasından yukarı kayarak çıkar.", "Each line slides up from behind an invisible edge.");
    public static string AnimMaskTip => L("Kısa ve güçlü sözler için. Her satıra bir-iki kelime yaz (Enter ile satır aç); büyük harf çok yakışır.",
        "For short, strong statements. Put one or two words per line (Enter for a new line); uppercase suits it.");
    public static string AnimMaskSample => L("Sabır,\nimanın\nyarısıdır", "Patience\nis half\nof faith");

    public static string AnimTracking => L("Harf aralığı toplanma", "Tracking in");
    public static string AnimTrackingDesc => L("Geniş aralıklı harfler yerine toplanırken belirir.", "Widely spaced letters gather into place.");
    public static string AnimTrackingTip => L("Tek kelimelik kavram başlıkları için (İhlas, Sabır, Tevhid). Alt satıra kısa bir açıklama ekle.",
        "For one-word concept titles. Add a short explanation as the second line.");
    public static string AnimTrackingSample => L("İhlas", "Sincerity");
    public static string AnimTrackingSampleSub => L("Samimiyetin adı", "The name of devotion");

    public static string AnimSettle => L("Yerine oturma", "Soft settle");
    public static string AnimSettleDesc => L("Biraz büyükten yumuşakça yerine oturur, zıplamaz.", "Settles in from slightly larger, no bounce.");
    public static string AnimSettleTip => L("Videonun ilk 1–3 saniyesindeki kanca cümlesi için. Kısa tut (3–5 kelime), ekranın üstünde dursun.",
        "For the hook in the first 1–3 seconds. Keep it short (3–5 words) and near the top.");
    public static string AnimSettleSample => L("Bunu duyunca şaşıracaksın", "This will surprise you");

    public static string AnimMarker => L("Vurgu kalemi", "Highlighter");
    public static string AnimMarkerDesc => L("Önemli kelimenin arkasından soldan sağa renkli bir şerit geçer.", "A colored stroke sweeps behind the key word.");
    public static string AnimMarkerTip => L("Cümledeki tek bir kilit kelimeyi öne çıkarmak için. Bir videoda en fazla 2–3 kez kullan, yoksa vurgu etkisini yitirir.",
        "To bring out one key word. Use it at most 2–3 times per video or it loses its punch.");
    public static string AnimMarkerSample => L("Asıl mesele niyettir", "Intention is what matters");

    public static string AnimCinema => L("Sinema jeneriği", "Cinema title");
    public static string AnimCinemaDesc => L("Ekran hafifçe kararır, ince harfli yazı yavaşça belirir.", "The picture dims and a thin title slowly appears.");
    public static string AnimCinemaTip => L("Videonun en başında konu başlığı ya da en sonda kapanış için. Kısa yaz; yavaş hızda en güzel görünür.",
        "For the topic title at the very start or a closing line at the end. Keep it short; looks best at slow speed.");
    public static string AnimCinemaSample => L("Bir yolculuğun hikâyesi", "The story of a journey");
    public static string AnimCinemaSampleSub => L("Hicret", "Hijra");

    public static string AnimLowerThird => L("Belgesel künyesi", "Lower third");
    public static string AnimLowerThirdDesc => L("İnce bir çizgi çizilir, isim çizginin altından çıkar, ardından unvan gelir.", "A thin line draws, the name rises under it, then the title.");
    public static string AnimLowerThirdTip => L("Konuşmacı ilk göründüğünde, 2–4. saniye arasında. Videoda bir kez yeter; alt satıra sohbetin adını yaz.",
        "When the speaker first appears, around seconds 2–4. Once per video is enough; put the talk's name in the second line.");
    public static string AnimLowerThirdSample => L("Konuşmacının Adı", "Speaker Name");
    public static string AnimLowerThirdSampleSub => L("Tevhid Sohbetleri · 3. Bölüm", "Talks on Faith · Part 3");

    public static string AnimSweep => L("Işık geçişi", "Light sweep");
    public static string AnimSweepDesc => L("Altın renkli yazının üzerinden yumuşak bir ışık süzülür.", "A soft light glides across golden text.");
    public static string AnimSweepTip => L("Tek kelimelik güçlü başlıklar için (Hicret, Sabır). Koyu sahnelerde en güzel görünür.",
        "For strong one-word titles. Looks best over darker footage.");
    public static string AnimSweepSample => L("Hicret", "Hijra");

    public static string AnimQuote => L("Alıntı", "Quote");
    public static string AnimQuoteDesc => L("Tırnak belirir, satırlar sırayla netleşir, kaynak en son gelir.", "Quote mark appears, lines come into focus, then the source.");
    public static string AnimQuoteTip => L("Ayet, hadis ya da büyüklerin sözleri için. Kaynağı alt satıra yaz; okunabilmesi için en az 4–5 sn ekranda kalsın.",
        "For verses, hadith or sayings. Put the source in the second line; keep it on screen at least 4–5 s so it can be read.");
    public static string AnimQuoteSample => L("Ameller\nniyetlere göredir.", "Deeds are judged\nby intentions.");
    public static string AnimQuoteSampleSub => L("Buhârî, Bed'ü'l-vahy 1", "Bukhari, 1");

    public static string AnimStamp => L("Yer / tarih damgası", "Place / date stamp");
    public static string AnimStampDesc => L("Belgesel köşe yazısı: harfler daktilo gibi tek tek düşer.", "Documentary corner caption, typed letter by letter.");
    public static string AnimStampTip => L("Bir olayın yerini ve zamanını anlatırken (Mekke · Miladi 610). Köşede küçük durur, konuşmayı bölmez.",
        "When the story moves to a place and time. Sits small in the corner without distracting.");
    public static string AnimStampSample => L("Mekke", "Mecca");
    public static string AnimStampSampleSub => L("Miladi 610", "610 AD");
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
        "• Yazı tipleri: Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri, Cormorant Garamond, IBM Plex Mono — SIL Open Font License 1.1\n" +
        "• Microsoft Visual C++ çalışma zamanı — Microsoft'un dağıtılabilir bileşeni\n" +
        "• .NET, WPF — MIT\n" +
        "• CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT\n" +
        "• CliWrap — MIT\n\n" +
        "Çerçeveler ve abone ol animasyonları uygulamanın kendisi tarafından çizilir.", "• ffmpeg / ffprobe — GPL (BtbN build, downloaded from the official GitHub page on first start)\n• yt-dlp — Unlicense (public domain)\n• Deno — MIT\n• whisper.cpp and Whisper.net — MIT\n• Whisper large-v3-turbo model (OpenAI) — MIT\n• Fonts: Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri, Cormorant Garamond, IBM Plex Mono — SIL Open Font License 1.1\n• Microsoft Visual C++ runtime — Microsoft redistributable component\n• .NET, WPF — MIT\n• CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT\n• CliWrap — MIT\n\nFrames and subscribe animations are drawn by the app itself.");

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
