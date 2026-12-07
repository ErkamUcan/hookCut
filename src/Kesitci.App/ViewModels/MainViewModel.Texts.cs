using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Subtitles;
using Kesitci.Core.Texts;

namespace Kesitci.App.ViewModels;

/// <summary>
/// Görünüm adımının "Yazı" sekmesi: altyazıdan bağımsız, animasyonlu yazılar. Yazılar kesit klasöründe
/// yazilar.json'da durur; son seçilen animasyon ve hız ayarlarda hatırlanır (sonraki yazı onunla başlar).
/// </summary>
public sealed partial class MainViewModel
{
    private bool _textsDirty;

    public ObservableCollection<TextItemViewModel> TextItems { get; } = [];
    public IReadOnlyList<SubtitleFont> TextFontList => SubtitleFonts.ForText;
    public int TextMinSize => TextOverlay.MinSize;
    public int TextMaxSize => TextOverlay.MaxSize;
    public int TextMinY => TextOverlay.MinY;
    public int TextMaxY => TextOverlay.MaxY;

    public IReadOnlyList<AnimationChoice> ModernAnimations { get; } =
        TextAnimations.All.Take(6).Select(a => new AnimationChoice(a)).ToList();
    public IReadOnlyList<AnimationChoice> FilmAnimations { get; } =
        TextAnimations.All.Skip(6).Select(a => new AnimationChoice(a)).ToList();

    public IReadOnlyList<ColorChoice> TextColorChoices { get; } =
    [
        new(Strings.TextColorWhite, "#FFFFFF"),
        new(Strings.TextColorCream, "#F5EBD7"),
        new(Strings.TextColorGold, "#D9C28E"),
        new(Strings.TextColorYellow, "#FFD400"),
        new(Strings.TextColorRose, "#F4B8B8"),
        new(Strings.TextColorSky, "#A9D6F5"),
        new(Strings.TextColorBlack, "#111111"),
    ];

    public IReadOnlyList<ColorChoice> TextAccentChoices { get; } =
    [
        new(Strings.TextColorYellow, "#FFD400"),
        new(Strings.TextColorWhite, "#FFFFFF"),
        new(Strings.TextColorCream, "#FFF9EA"),
        new(Strings.TextColorGold, "#D9C28E"),
        new(Strings.TextColorRose, "#F4B8B8"),
        new(Strings.TextColorSky, "#A9D6F5"),
        new("#DE030E", "#DE030E"),
    ];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedText))]
    private TextItemViewModel? _selectedTextItem;

    [ObservableProperty] private bool _hasTextItems;

    public bool HasSelectedText => SelectedTextItem is not null;

    partial void OnSelectedTextItemChanged(TextItemViewModel? value)
    {
        SyncTextChoices();
        // Önizleme yazının tamamen göründüğü ana gelsin.
        if (value is not null) LookPreviewSeconds = Math.Min(value.Start + Math.Min(2, value.Duration * 0.6), LookDuration);
    }

    private void SyncTextChoices()
    {
        var item = SelectedTextItem;
        foreach (var choice in ModernAnimations.Concat(FilmAnimations)) choice.IsSelected = item?.Overlay.Animation == choice.Id;
        foreach (var choice in TextColorChoices) choice.IsSelected = item?.Color == choice.Hex;
        foreach (var choice in TextAccentChoices) choice.IsSelected = item?.AccentColor == choice.Hex;
    }

    private void LoadTexts(Clip clip)
    {
        TextItems.Clear();
        try
        {
            if (File.Exists(clip.TextDataPath))
                foreach (var overlay in TextOverlayDocument.FromJson(File.ReadAllText(clip.TextDataPath)).Items)
                    TextItems.Add(new TextItemViewModel(overlay, OnTextsEdited));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            _log.Error("yazilar.json okunamadı: " + clip.TextDataPath, ex);
        }
        HasTextItems = TextItems.Count > 0;
        SelectedTextItem = TextItems.FirstOrDefault();
        _textsDirty = false;
    }

    private void OnTextsEdited()
    {
        _textsDirty = true;
        SyncTextChoices();
        ScheduleLookUpdate();
    }

    private void SaveTextsIfDirty()
    {
        if (!_textsDirty || _clip is null) return;
        try
        {
            var document = new TextOverlayDocument { Items = TextItems.Select(t => t.Overlay).ToList() };
            if (document.Items.Count == 0 && !File.Exists(_clip.TextDataPath)) { _textsDirty = false; return; }
            File.WriteAllText(_clip.TextDataPath, document.ToJson(), new UTF8Encoding(false));
            _textsDirty = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.Error("yazilar.json yazılamadı.", ex);
        }
    }

    /// <summary>Gösterilecek yazı varsa yazı katmanının ASS içeriği; yoksa null.</summary>
    private string? BuildTextAss() => TextAssBuilder.Build(TextItems.Select(t => t.Overlay).ToList());

    [RelayCommand]
    private void AddText()
    {
        var settings = _settings.Current;
        var overlay = TextOverlay.Create(settings.LastTextAnimation, LookPreviewSeconds);
        overlay.Speed = settings.LastTextSpeed;
        var item = new TextItemViewModel(overlay, OnTextsEdited);
        TextItems.Add(item);
        HasTextItems = true;
        SelectedTextItem = item;
        OnTextsEdited();
    }

    [RelayCommand]
    private void RemoveText(TextItemViewModel? item)
    {
        item ??= SelectedTextItem;
        if (item is null) return;
        var index = TextItems.IndexOf(item);
        TextItems.Remove(item);
        HasTextItems = TextItems.Count > 0;
        SelectedTextItem = TextItems.Count == 0 ? null : TextItems[Math.Clamp(index, 0, TextItems.Count - 1)];
        OnTextsEdited();
    }

    [RelayCommand]
    private void SelectTextAnimation(TextAnimation animation)
    {
        if (SelectedTextItem is not { } item) return;
        item.ChangeAnimation(animation);
        RememberTextChoice(item);
        LookPreviewSeconds = Math.Min(item.Start + Math.Min(2, item.Duration * 0.6), LookDuration);
    }

    /// <summary>Hız ve animasyon bir sonraki yazı için hatırlanır.</summary>
    private void RememberTextChoice(TextItemViewModel item)
    {
        var settings = _settings.Current.Clone();
        settings.LastTextAnimation = item.Overlay.Animation;
        settings.LastTextSpeed = item.Overlay.Speed;
        _settings.Save(settings);
    }

    [RelayCommand]
    private void SetTextColor(string hex)
    {
        if (SelectedTextItem is { } item) item.Color = hex;
    }

    [RelayCommand]
    private void SetTextAccent(string hex)
    {
        if (SelectedTextItem is { } item) item.AccentColor = hex;
    }

    [RelayCommand]
    private void TextStartHere()
    {
        if (SelectedTextItem is { } item) item.Start = Math.Min(LookPreviewSeconds, Math.Max(0, LookDuration - 1));
    }

    [RelayCommand]
    private void NudgeTextStart(string delta)
    {
        if (SelectedTextItem is not { } item) return;
        item.Start = Math.Clamp(item.Start + double.Parse(delta, System.Globalization.CultureInfo.InvariantCulture), 0,
            Math.Max(0, LookDuration - 1));
        LookPreviewSeconds = Math.Min(item.Start + Math.Min(2, item.Duration * 0.6), LookDuration);
    }

    /// <summary>Yazının başından itibaren oynatır (oynatma önizlemesi ~10 sn).</summary>
    [RelayCommand]
    private async Task PlayText()
    {
        if (SelectedTextItem is not { } item) return;
        StopPlayback();
        RememberTextChoice(item);
        _lookTimer?.Stop();
        LookPreviewSeconds = Math.Min(item.Start + 0.3, LookDuration);
        await TogglePlayback();
    }
}
