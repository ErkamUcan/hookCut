<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="src/Kesitci.App/Assets/icon-dark-512.png">
    <img src="brand/hookcut-icon-black-red.png" alt="HookCut" width="120">
  </picture>
</p>

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="src/Kesitci.App/Assets/wordmark-dark.png">
    <img src="brand/hookcut-wordmark-black-red.png" alt="HOOKCUT" width="360">
  </picture>
</p>

<p align="center">
  Uzun YouTube videolarından dakikalar içinde YouTube Shorts üreten ücretsiz Windows uygulaması.<br>
  <em>A free Windows app that turns long YouTube videos into ready-to-post Shorts.</em>
</p>

<p align="center">
  <a href="https://github.com/ErkamUcan/hookCut/releases/latest"><b>⬇ İndir / Download (Windows)</b></a>
</p>

---

<p align="center">
  <img src="docs/screenshots/03-altyazi.png" alt="HookCut — altyazı ve görünüm" width="820">
</p>

## Türkçe

### Ne yapar?

1. **Kesit** — YouTube linkini ya da bilgisayarındaki bir videoyu seç, başlangıç ve bitişi gir. −/+ tuşlarıyla saniye saniye
   ayarlarken o kısım çalar, cümlenin başını ve sonunu duyarak bulursun.
2. **Kadraj** — Konuşmacıyı dikey (9:16) kadraja al; arka plan otomatik bulanıklaşır. Aynı videodan yeni kesitte kadraj hatırlanır.
3. **Görünüm** — İsteğe bağlı:
   - **Otomatik altyazı** (Whisper, internetsiz çalışır): kelime kelime vurgulu, 5 hazır stil, 6 yazı tipi, boyut/konum/renk ayarı.
     Satırlar kolayca düzeltilir, kelimeye tıklayınca vurgulanır, **Arapça ayet/hadis** satırı ve meali eklenebilir.
     Dini terimler listesi ve "hep böyle düzelt" kuralları.
   - **Hazır altyazı**: bilgisayardaki .srt / .vtt / .ass dosyası ya da **YouTube videosunun altyazısı**; yalnızca kesitin
     aralığı alınır, satırlar aynı ekranda düzeltilir.
   - **Ekran yazısı**: altyazıdan bağımsız, **11 animasyonlu yazı** (netleşerek belirme, kelime kelime yükselme, perde
     açılışı, vurgu kalemi, sinema jeneriği, belgesel künyesi, alıntı, yer/tarih damgası…), 5 kademe hız ve her animasyon
     için kullanım ipucu.
   - **Giriş/çıkış efektleri** (7 çeşit: siyahtan açılma, bulanıktan netleşme, yavaş yakınlaşma, sinema bantları, ışık
     sızması, siyah-beyazdan renge…); ses de birlikte yumuşar.
   - **Logo**, **çerçeve** (8 hazır + kendi çerçeven) ve **abone ol animasyonu** (4 çeşit).
   - Önizleme sonuçla birebir aynıdır ve **hızlıdır** (düşük çözünürlüklü önizleme kopyası, son video tam kalite);
     **▶ Oynat** ile altyazılı ve sesli izlersin.
4. **Metin** — Yapay zekâdan (ChatGPT, Gemini vb.) aldığın başlık/açıklama metnini yapıştır; klasör ve dosyalar otomatik
   adlandırılır. İstersen metinsiz bitir.

Seçtiğin stil, logo, çerçeve ve animasyon **kanal şablonu** olarak hatırlanır; sonraki videoda tek tıkla aynı görünüm.

| Kesit | Kadraj |
| --- | --- |
| <img src="docs/screenshots/01-kesit.png" width="420"> | <img src="docs/screenshots/02-kadraj.png" width="420"> |
| **Yazı stili** | **Abone ol animasyonu** |
| <img src="docs/screenshots/04-yazi-stili.png" width="420"> | <img src="docs/screenshots/05-abone.png" width="420"> |

### Kurulum

1. [Releases](https://github.com/ErkamUcan/hookCut/releases/latest) sayfasından `HookCut-Setup-x.y.z.exe` dosyasını indir ve çalıştır.
   Yönetici yetkisi istemez.
2. İlk açılışta gerekli ücretsiz araçlar (yt-dlp, ffmpeg, deno — yaklaşık 270 MB) resmi kaynaklarından indirilir.
3. Altyazıyı ilk kullandığında konuşma tanıma modeli (yaklaşık 574 MB) bir kez indirilir.

> Windows "bilinmeyen yayımcı" uyarısı gösterirse **Ek bilgi → Yine de çalıştır**'a bas (uygulama imzasız).

### Gereksinimler

- Windows 10/11 (64 bit). Altyazı özelliği Windows 11 ister.
- Ekran kartı gerekmez; varsa altyazı çok daha hızlı çıkar (ör. 1 dakikalık konuşma: ekran kartıyla ~20 sn, yalnızca işlemciyle birkaç dakika).
- Arayüz dili: Türkçe ya da İngilizce (Ayarlar → Arayüz dili).

### Kullanım notu

HookCut'ı kendi videoların ya da kullanma iznin olan içerikler için kullan. Başkasına ait videoları indirmek ve yayımlamak
YouTube kurallarına ve telif haklarına aykırı olabilir.

---

## English

### What it does

1. **Clip** — Paste a YouTube link or pick a video from your computer, set start and end. Adjust second by second with −/+
   and hear that exact moment, so you never cut a sentence in half.
2. **Framing** — Frame the speaker for vertical (9:16) video with an automatic blurred background. Framing is remembered
   for the next clip of the same video.
3. **Look** — Optional:
   - **Auto subtitles** (Whisper, works offline): word-by-word highlight, 5 presets, 6 fonts, size/position/color.
     Easy line editing, click a word to emphasize it, Arabic verse lines with translation, custom terms and corrections.
   - **Existing subtitles**: load an .srt / .vtt / .ass file or **the YouTube video's subtitles**; only the clip's part is used.
   - **On-screen text**: **11 animated text styles** independent of subtitles (blur in, word-by-word rise, mask reveal,
     highlighter, cinema title, lower third, quote, place/date stamp…), 5 speed levels and a usage tip for each.
   - **Intro/outro effects** (7 styles: fade from black, blur to focus, slow push, cinema bars, light leak,
     black & white to color…); audio fades along.
   - **Logo**, **frames** (8 built-in + your own) and **subscribe animations** (4 styles).
   - The preview matches the output exactly and is **fast** (low-resolution preview copy, full-quality output);
     **▶ Play** shows it with subtitles and sound.
4. **Text** — Paste the title/description you got from an AI (ChatGPT, Gemini, …); the folder and files are named
   automatically. Or finish without text.

Your style, logo, frame and animation are saved as a **channel template** for the next video.

### Install

1. Download `HookCut-Setup-x.y.z.exe` from [Releases](https://github.com/ErkamUcan/hookCut/releases/latest) and run it.
   No administrator rights needed.
2. On first start, the free helper tools (yt-dlp, ffmpeg, deno — about 270 MB) are downloaded from their official sources.
3. The speech recognition model (about 574 MB) is downloaded once, the first time you use subtitles.

> If Windows shows an "unknown publisher" warning, click **More info → Run anyway** (the app is not code-signed).

### Requirements

- Windows 10/11 (64-bit). Subtitles require Windows 11.
- No graphics card needed; with one, subtitles are much faster.
- UI language: Turkish or English (Settings → App language).

### Usage note

Use HookCut for your own videos or content you have permission to use. Downloading and publishing other people's
videos may violate YouTube's rules and copyright.

---

## Build from source

```
dotnet build Kesitci.sln
dotnet test tests/Kesitci.Tests
dotnet publish src/Kesitci.App -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
"%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe" installer\HookCut.iss
```

Requires the .NET 11 SDK; the installer is built with [Inno Setup 6](https://jrsoftware.org/isinfo.php).

## Third-party software

| Component | License |
| --- | --- |
| [ffmpeg](https://ffmpeg.org) ([BtbN builds](https://github.com/BtbN/FFmpeg-Builds), downloaded at first start) | GPL |
| [yt-dlp](https://github.com/yt-dlp/yt-dlp) | Unlicense |
| [Deno](https://deno.com) | MIT |
| [whisper.cpp](https://github.com/ggerganov/whisper.cpp), [Whisper.net](https://github.com/sandrohanea/whisper.net) | MIT |
| Whisper large-v3-turbo model (OpenAI) | MIT |
| Montserrat, Poppins, Bebas Neue, Anton, Abril Fatface, Amiri fonts | SIL Open Font License 1.1 |
| Microsoft Visual C++ Runtime | Microsoft redistributable |
| .NET / WPF, CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection, CliWrap | MIT |
