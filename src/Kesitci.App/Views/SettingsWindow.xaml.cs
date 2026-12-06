using System.IO;
using System.Windows;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Infrastructure;

namespace Kesitci.App.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsService _settings;
    private readonly UiService _ui;
    private readonly AppSettings _draft;

    /// <summary>Kullanıcı "Araçları güncelle"ye bastıysa true; güncelleme ana pencerede ilerleme çubuğuyla yapılır.</summary>
    public bool UpdateToolsRequested { get; private set; }

    /// <summary>Kullanıcı "Modeli indir"e bastıysa true; indirme ana pencerede ilerleme çubuğuyla yapılır.</summary>
    public bool DownloadModelRequested { get; private set; }

    public sealed record LanguageChoice(string Code, string Name);

    public static readonly IReadOnlyList<LanguageChoice> Languages =
    [
        new("tr", Strings.LanguageTurkish),
        new("ar", Strings.LanguageArabic),
        new("en", Strings.LanguageEnglish),
        new("auto", Strings.LanguageAuto),
    ];

    /// <summary>Arayüz dili değiştiyse true; uygulama yeniden başlatılarak uygulanır.</summary>
    public bool UiLanguageChanged { get; private set; }

    public static readonly IReadOnlyList<LanguageChoice> UiLanguages =
    [
        new("tr", Strings.UiLanguageTurkish),
        new("en", Strings.UiLanguageEnglish),
    ];

    public SettingsWindow(SettingsService settings, UiService ui, int updateSizeMb, bool modelInstalled, int modelSizeMb)
    {
        _settings = settings;
        _ui = ui;
        _draft = settings.Current.Clone();
        InitializeComponent();

        RootText.Text = _draft.EffectiveOutputRoot;
        ZoomSlider.Value = _draft.ForegroundHeight;
        TagsBox.Text = _draft.FixedTags;
        UpdateHint.Text = string.Format(Strings.SettingsUpdateToolsHint, updateSizeMb);

        UiLanguageBox.ItemsSource = UiLanguages;
        UiLanguageBox.SelectedValue = _draft.UiLanguage == "en" ? "en" : "tr";

        LanguageBox.ItemsSource = Languages;
        LanguageBox.SelectedValue = Languages.Any(l => l.Code == _draft.SubtitleLanguage) ? _draft.SubtitleLanguage : "tr";

        ModelStatus.Text = modelInstalled ? Strings.SettingsModelInstalled : Strings.SettingsModelMissing;
        ModelButton.Content = string.Format(Strings.SettingsModelDownload, modelSizeMb);
        ModelButton.Visibility = modelInstalled ? Visibility.Collapsed : Visibility.Visible;
    }

    private void DownloadModel_Click(object sender, RoutedEventArgs e)
    {
        DownloadModelRequested = true;
        Save_Click(sender, e);
    }

    private void About_Click(object sender, RoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();

    private void UpdateTools_Click(object sender, RoutedEventArgs e)
    {
        UpdateToolsRequested = true;
        Save_Click(sender, e);
    }

    private void ChangeRoot_Click(object sender, RoutedEventArgs e)
    {
        var folder = _ui.PickFolder(Strings.SettingsOutputRoot, _draft.EffectiveOutputRoot);
        if (folder is null) return;
        _draft.OutputRoot = folder;
        RootText.Text = folder;
    }

    private void ResetRoot_Click(object sender, RoutedEventArgs e)
    {
        _draft.OutputRoot = null;
        RootText.Text = _draft.EffectiveOutputRoot;
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(AppPaths.LogsDir);
        _ui.OpenFolder(AppPaths.LogsDir);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _draft.ForegroundHeight = (int)ZoomSlider.Value;
        _draft.FixedTags = TagsBox.Text.Trim();
        _draft.SubtitleLanguage = LanguageBox.SelectedValue as string ?? "tr";
        var uiLanguage = UiLanguageBox.SelectedValue as string ?? "tr";
        UiLanguageChanged = uiLanguage != _settings.Current.UiLanguage;
        _draft.UiLanguage = uiLanguage;
        _settings.Save(_draft);
        DialogResult = true;
    }
}
