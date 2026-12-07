using CommunityToolkit.Mvvm.ComponentModel;
using Kesitci.Core;
using Kesitci.Core.Subtitles;
using Kesitci.Core.Texts;

namespace Kesitci.App.ViewModels;

/// <summary>Görünüm adımındaki "Yazı" sekmesinde bir yazı: listede satır, seçilince düzenleyicide alanlar.</summary>
public sealed partial class TextItemViewModel : ObservableObject
{
    private readonly Action _changed;

    public TextItemViewModel(TextOverlay overlay, Action changed)
    {
        Overlay = overlay;
        _changed = changed;
    }

    public TextOverlay Overlay { get; }

    public TextAnimationInfo Info => TextAnimations.Get(Overlay.Animation);
    public string AnimationName => Info.Name;
    public string Description => Info.Description;
    public string Tip => Strings.TextTipPrefix + Info.Tip;
    public bool UsesSubText => Info.UsesSubText;
    public bool UsesHighlight => Info.UsesHighlight;
    public bool UsesAccent => Info.UsesAccent;

    /// <summary>Listede görünen kısa ad: yazının ilk satırı.</summary>
    public string Title
    {
        get
        {
            var first = Overlay.Text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
            return first.Length > 34 ? first[..33] + "…" : first;
        }
    }

    public string TimeText => $"{SubtitleDocument.FormatTime(Overlay.Start)} · {string.Format(Strings.TextSecondsFormat, Overlay.Duration)}";
    public string StartText => SubtitleDocument.FormatTime(Overlay.Start);
    public string DurationText => string.Format(Strings.TextSecondsFormat, Overlay.Duration);
    public string SpeedText => TextAnimations.SpeedName(Overlay.Speed);

    public string Text
    {
        get => Overlay.Text;
        set => Set(() => Overlay.Text = value ?? "", nameof(Text), nameof(Title));
    }

    public string SubText
    {
        get => Overlay.SubText;
        set => Set(() => Overlay.SubText = value ?? "", nameof(SubText));
    }

    public string HighlightWord
    {
        get => Overlay.HighlightWord;
        set => Set(() => Overlay.HighlightWord = value ?? "", nameof(HighlightWord));
    }

    /// <summary>Hız kaydırıcısı: 0 = çok yavaş … 4 = çok hızlı.</summary>
    public int SpeedIndex
    {
        get => (int)Overlay.Speed;
        set => Set(() => Overlay.Speed = (TextSpeed)Math.Clamp(value, 0, 4), nameof(SpeedIndex), nameof(SpeedText));
    }

    public string Font
    {
        get => Overlay.Font;
        set => Set(() => Overlay.Font = value, nameof(Font));
    }

    public string Color
    {
        get => Overlay.Color;
        set => Set(() => Overlay.Color = value, nameof(Color));
    }

    public string AccentColor
    {
        get => Overlay.AccentColor;
        set => Set(() => Overlay.AccentColor = value, nameof(AccentColor));
    }

    public int Size
    {
        get => Overlay.Size;
        set => Set(() => Overlay.Size = Math.Clamp(value, TextOverlay.MinSize, TextOverlay.MaxSize), nameof(Size));
    }

    public int Y
    {
        get => Overlay.Y;
        set => Set(() => Overlay.Y = Math.Clamp(value, TextOverlay.MinY, TextOverlay.MaxY), nameof(Y));
    }

    public double Start
    {
        get => Overlay.Start;
        set => Set(() => Overlay.Start = Math.Max(0, Math.Round(value, 1)), nameof(Start), nameof(StartText), nameof(TimeText));
    }

    public double Duration
    {
        get => Overlay.Duration;
        set => Set(() => Overlay.Duration = Math.Clamp(Math.Round(value, 1), 1, 20), nameof(Duration), nameof(DurationText), nameof(TimeText));
    }

    /// <summary>Animasyon değişince o animasyonun varsayılan görünümü gelir; yazı örnek metinse yenisiyle değişir.</summary>
    public void ChangeAnimation(TextAnimation animation)
    {
        if (animation == Overlay.Animation) return;
        var old = Info;
        var info = TextAnimations.Get(animation);
        if (Overlay.Text == old.SampleText) Overlay.Text = info.SampleText;
        if (Overlay.SubText == old.SampleSubText || !info.UsesSubText) Overlay.SubText = info.SampleSubText;
        Overlay.Animation = animation;
        info.ApplyDefaults(Overlay);
        OnPropertyChanged(string.Empty);
        _changed();
    }

    private void Set(Action apply, params string[] names)
    {
        apply();
        foreach (var name in names) OnPropertyChanged(name);
        _changed();
    }
}

/// <summary>Düzenleyicideki animasyon düğmesi (seçili olan vurgulu).</summary>
public sealed partial class AnimationChoice(TextAnimationInfo info) : ObservableObject
{
    public TextAnimation Id { get; } = info.Id;
    public string Name { get; } = info.Name;
    public string Description { get; } = info.Description;
    [ObservableProperty] private bool _isSelected;
}
