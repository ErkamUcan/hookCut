using Kesitci.Core.Text;

namespace Kesitci.Tests;

public class GeminiPromptTests
{
    private static string RealPromptFile()
    {
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir, "Kesitci.sln"))) dir = Path.GetDirectoryName(dir)!;
        return File.ReadAllText(Path.Combine(dir, "src", "Kesitci.App", "Resources", "gemini-prompt.txt"));
    }

    [Fact]
    public void Extracts_only_text_between_markers()
    {
        var text = GeminiPrompt.ExtractInstructions(RealPromptFile(), "#kanal #konu");

        Assert.StartsWith("Sen bir YouTube Shorts editörüsün.", text);
        Assert.EndsWith(".mp4", text);
        Assert.DoesNotContain("KOPYALA", text);
        Assert.DoesNotContain("İSTEĞE BAĞLI", text);
        Assert.Contains("Etiketler: #kanal #konu <kesitin", text);
        Assert.DoesNotContain("[SABİT ETİKETLERİN]", text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Removes_placeholder_when_tags_empty(string? tags)
    {
        var text = GeminiPrompt.ExtractInstructions(RealPromptFile(), tags);
        Assert.Contains("Etiketler: <kesitin", text);
        Assert.DoesNotContain("[SABİT ETİKETLERİN]", text);
    }

    [Fact]
    public void Extracts_suggestion_question()
    {
        var question = GeminiPrompt.ExtractSuggestionQuestion(RealPromptFile());
        Assert.StartsWith("Bu videoda Shorts'a uygun", question);
        Assert.EndsWith("Bu cevapta şablonu kullanma.", question);
    }
}
