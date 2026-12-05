using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;

namespace Kesitci.Tests;

/// <summary>Türkçe karakterli ve boşluklu yollarda klasör/dosya işlemleri.</summary>
public sealed class ClipFolderServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "Kesitçi Test ğüşıöç " + Guid.NewGuid().ToString("N")[..8], "Shorts");
    private readonly ClipFolderService _service = new(new NullLog());

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent)) Directory.Delete(parent, true);
    }

    private Clip NewClip(bool withVertical = true)
    {
        var folder = _service.CreateFolder(_root, "1339_1439");
        File.WriteAllText(Path.Combine(folder, "1339_1439.mp4"), "yatay");
        var state = new ClipState
        {
            Link = "https://www.youtube.com/watch?v=N6n2_Y4omto",
            Start = "13:39", End = "14:39", Code = "1339_1439",
            HorizontalFile = "1339_1439.mp4",
        };
        if (withVertical)
        {
            File.WriteAllText(Path.Combine(folder, "1339_1439 - dikey.mp4"), "dikey");
            state.VerticalFile = "1339_1439 - dikey.mp4";
        }
        var clip = new Clip(folder, state);
        _service.SaveState(clip);
        return clip;
    }

    [Fact]
    public void Creates_unique_folders()
    {
        var a = _service.CreateFolder(_root, "1339_1439");
        var b = _service.CreateFolder(_root, "1339_1439");
        var c = _service.CreateFolder(_root, "1339_1439");
        Assert.Equal("1339_1439", Path.GetFileName(a));
        Assert.Equal("1339_1439_2", Path.GetFileName(b));
        Assert.Equal("1339_1439_3", Path.GetFileName(c));
    }

    [Fact]
    public void Save_text_renames_everything()
    {
        var clip = NewClip();
        const string name = "1339_1439 - Tevhid Bilmek Değil Birlemektir";

        var result = _service.SaveText(clip, name, "Gemini metni ğüş", _ => true);

        Assert.True(result.Saved);
        Assert.Null(result.Warning);
        Assert.Equal(Path.Combine(_root, name), clip.Folder);
        Assert.True(File.Exists(Path.Combine(clip.Folder, name + ".mp4")));
        Assert.True(File.Exists(Path.Combine(clip.Folder, name + " - dikey.mp4")));
        Assert.Equal("Gemini metni ğüş", File.ReadAllText(Path.Combine(clip.Folder, name + ".txt")));
        Assert.False(Directory.Exists(Path.Combine(_root, "1339_1439")));

        var reloaded = _service.Load(clip.Folder);
        Assert.Equal(name + ".mp4", reloaded.State.HorizontalFile);
        Assert.Equal(name + ".txt", reloaded.State.TextFile);
        Assert.Equal("13:39", reloaded.State.Start);
    }

    [Fact]
    public void Saving_again_asks_before_replacing_text()
    {
        var clip = NewClip();
        _service.SaveText(clip, "1339_1439 - Ad", "ilk", _ => true);

        var declined = _service.SaveText(clip, "1339_1439 - Ad", "ikinci", _ => false);
        Assert.False(declined.Saved);
        Assert.Equal("ilk", File.ReadAllText(clip.TextPath!));

        var asked = false;
        _service.SaveText(clip, "1339_1439 - Ad", "ikinci", _ => asked = true);
        Assert.True(asked);
        Assert.Equal("ikinci", File.ReadAllText(clip.TextPath!));
    }

    [Fact]
    public void Renaming_to_new_name_moves_old_text()
    {
        var clip = NewClip();
        _service.SaveText(clip, "1339_1439 - Eski", "metin", _ => true);
        _service.SaveText(clip, "1339_1439 - Yeni", "metin", _ => true);

        Assert.Equal(Path.Combine(_root, "1339_1439 - Yeni"), clip.Folder);
        Assert.Equal(["1339_1439 - Yeni - dikey.mp4", "1339_1439 - Yeni.mp4", "1339_1439 - Yeni.txt", "kesit.json"],
            Directory.GetFiles(clip.Folder).Select(Path.GetFileName).Order());
    }

    [Fact]
    public void Existing_target_folder_gets_suffix()
    {
        Directory.CreateDirectory(Path.Combine(_root, "1339_1439 - Ad"));
        var clip = NewClip();
        _service.SaveText(clip, "1339_1439 - Ad", "metin", _ => true);
        Assert.Equal(Path.Combine(_root, "1339_1439 - Ad (2)"), clip.Folder);
    }

    [Fact]
    public void Open_video_keeps_text_and_warns()
    {
        var clip = NewClip();
        using (File.Open(clip.HorizontalPath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var result = _service.SaveText(clip, "1339_1439 - Ad", "metin", _ => true);
            Assert.True(result.Saved);
            Assert.NotNull(result.Warning);
            Assert.True(File.Exists(Path.Combine(clip.Folder, "1339_1439 - Ad.txt")));
        }
    }

    [Fact]
    public void Loads_folder_without_state_file()
    {
        var folder = Path.Combine(_root, "10210_10300 - Elle Yapılmış");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "10210_10300 - Elle Yapılmış.mp4"), "x");
        File.WriteAllText(Path.Combine(folder, "10210_10300 - Elle Yapılmış - dikey.mp4"), "x");

        var clip = _service.Load(folder);

        Assert.Equal("10210_10300 - Elle Yapılmış.mp4", clip.State.HorizontalFile);
        Assert.Equal("10210_10300 - Elle Yapılmış - dikey.mp4", clip.State.VerticalFile);
        Assert.Equal("10210_10300", clip.State.Code);
        Assert.Equal("1:02:10-1:03:00", clip.MinutesText);
    }

    [Fact]
    public void Loading_folder_without_video_fails_clearly()
    {
        var folder = Path.Combine(_root, "boş");
        Directory.CreateDirectory(folder);
        var ex = Assert.Throws<UserFacingException>(() => _service.Load(folder));
        Assert.Equal(Kesitci.Core.Strings.LoadFolderNoVideo, ex.Message);
    }

    private sealed class NullLog : IAppLog
    {
        public string CurrentFile => "";
        public void Info(string message) { }
        public void Error(string message, Exception? ex = null) { }
    }
}
