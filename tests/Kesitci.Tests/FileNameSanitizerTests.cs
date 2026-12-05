using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class FileNameSanitizerTests
{
    [Theory]
    [InlineData("1339_1439 - Tevhid: Bilmek Değil", "1339_1439 - Tevhid Bilmek Değil")]
    [InlineData("Neden? Niçin?", "Neden Niçin")]
    [InlineData("ve/veya \\ * < > | \"x\"", "ve veya x")]
    [InlineData("Çok   boşluklu   ad", "Çok boşluklu ad")]
    [InlineData("Sonunda nokta...", "Sonunda nokta")]
    [InlineData("  kenar boşlukları . ", "kenar boşlukları")]
    [InlineData("Kur'an ve İhlas", "Kur'an ve İhlas")]
    [InlineData("sekme\tvar", "sekme var")]
    public void Sanitizes(string input, string expected)
    {
        Assert.Equal(expected, FileNameSanitizer.Sanitize(input));
    }

    [Fact]
    public void Limits_length()
    {
        Assert.True(FileNameSanitizer.Sanitize(new string('a', 400)).Length <= 150);
    }
}
