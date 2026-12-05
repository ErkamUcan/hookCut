using Kesitci.Core;
using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class GeminiTextParserTests
{
    private const string Code = "1339_1439";

    private static string Answer(string fileNameSection) => $"""
        Başlık Önerileri
        Merak Uyandıran: Tevhid nedir?

        İlk 3 Saniye İçin Kanca (Hook) Metinleri
        "Bunu bilmeyen..."

        Shorts Açıklaması ve Etiketler
        Açıklama: Kısa bir özet.
        Etiketler: #tevhid #shorts

        {fileNameSection}
        """;

    [Fact]
    public void Reads_name_from_line_below_header()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n1339_1439 - Tevhid Bilmek Değil Birlemektir.mp4"), Code);
        Assert.True(result.IsValid);
        Assert.Equal("1339_1439 - Tevhid Bilmek Değil Birlemektir", result.FileName);
        Assert.Null(result.Warning);
    }

    [Fact]
    public void Reads_name_from_same_line()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı: 1339_1439 - Tevhid Bilmek.mp4"), Code);
        Assert.Equal("1339_1439 - Tevhid Bilmek", result.FileName);
    }

    [Fact]
    public void Skips_blank_lines_below_header()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n\n   \n1339_1439 - Tevhid"), Code);
        Assert.Equal("1339_1439 - Tevhid", result.FileName);
    }

    [Theory]
    [InlineData("**Dosya Adı**\n`1339_1439 - Tevhid Bilmek.mp4`")]
    [InlineData("### Dosya Adı\n**1339_1439 - Tevhid Bilmek.mp4**")]
    [InlineData("**Dosya Adı:** \"1339_1439 - Tevhid Bilmek.mp4\"")]
    [InlineData("## 4. Dosya Adı\n- 1339_1439 - Tevhid Bilmek.MP4")]
    [InlineData("Dosya Adı\n_1339_1439 - Tevhid Bilmek_")]
    [InlineData("Dosya Adı\r\n“1339_1439 - Tevhid Bilmek.mp4”\r\n")]
    public void Strips_markdown(string section)
    {
        var result = GeminiTextParser.Parse(Answer(section), Code);
        Assert.True(result.IsValid);
        Assert.Equal("1339_1439 - Tevhid Bilmek", result.FileName);
    }

    [Fact]
    public void Removes_invalid_windows_characters()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n1339_1439 - Tevhid: Bilmek mi?  Birlemek mi?.mp4"), Code);
        Assert.Equal("1339_1439 - Tevhid Bilmek mi Birlemek mi", result.FileName);
    }

    [Fact]
    public void Keeps_apostrophes()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n1339_1439 - Kur'an'ın Dili.mp4"), Code);
        Assert.Equal("1339_1439 - Kur'an'ın Dili", result.FileName);
    }

    [Fact]
    public void Warns_when_name_belongs_to_another_clip()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n1500_1600 - Başka Kesit.mp4"), Code);
        Assert.True(result.IsValid);
        Assert.Equal("1500_1600 - Başka Kesit", result.FileName);
        Assert.NotNull(result.Warning);
        Assert.Contains("1500_1600", result.Warning);
    }

    [Fact]
    public void Prefixes_code_when_missing()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\nTevhid Bilmek Değil.mp4"), Code);
        Assert.Equal("1339_1439 - Tevhid Bilmek Değil", result.FileName);
        Assert.Null(result.Warning);
    }

    [Fact]
    public void Does_not_treat_longer_code_as_match()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n1339_14390 - Yanlış.mp4"), Code);
        Assert.NotNull(result.Warning);
    }

    [Fact]
    public void Works_without_known_code()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\nTevhid.mp4"), null);
        Assert.Equal("Tevhid", result.FileName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Merhaba, bu rastgele bir metin.")]
    [InlineData("Dosya Adı\n1339_1439 - Tevhid.mp4")]
    [InlineData("Başlık Önerileri\nMerak: x")]
    public void Rejects_non_gemini_text(string text)
    {
        var result = GeminiTextParser.Parse(text, Code);
        Assert.False(result.IsValid);
        Assert.Equal(Strings.GeminiNotRecognized, result.Error);
    }

    [Fact]
    public void Rejects_empty_file_name()
    {
        var result = GeminiTextParser.Parse(Answer("Dosya Adı\n**  **\n"), Code);
        Assert.False(result.IsValid);
        Assert.Equal(Strings.GeminiFileNameMissing, result.Error);
    }
}
