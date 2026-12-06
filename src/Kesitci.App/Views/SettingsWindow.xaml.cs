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

    public SettingsWindow(SettingsService settings, UiService ui, int updateSizeMb)
    {
        _settings = settings;
        _ui = ui;
        _draft = settings.Current.Clone();
        InitializeComponent();

        RootText.Text = _draft.EffectiveOutputRoot;
        ZoomSlider.Value = _draft.ForegroundHeight;
        TagsBox.Text = _draft.FixedTags;
        UpdateHint.Text = string.Format(Strings.SettingsUpdateToolsHint, updateSizeMb);
    }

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
        _settings.Save(_draft);
        DialogResult = true;
    }
}
