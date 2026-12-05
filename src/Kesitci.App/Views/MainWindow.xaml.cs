using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using Kesitci.App.Services;
using Kesitci.App.ViewModels;
using Kesitci.Core;

namespace Kesitci.App.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly UiService _ui;
    private bool _closingAfterCancel;

    public MainWindow(MainViewModel vm, UiService ui)
    {
        _vm = vm;
        _ui = ui;
        InitializeComponent();
        DataContext = vm;
        Loaded += (_, _) => vm.Initialize();
    }

    private void GeminiMenuButton_Click(object sender, RoutedEventArgs e)
    {
        var menu = GeminiMenuButton.ContextMenu!;
        menu.PlacementTarget = GeminiMenuButton;
        menu.Placement = PlacementMode.Bottom;
        menu.DataContext = DataContext;
        menu.IsOpen = true;
    }

    protected override async void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (!_vm.IsBusy || _closingAfterCancel) return;

        e.Cancel = true;
        if (!_ui.Confirm(Strings.ExitWhileBusyQuestion)) return;

        // Yarım dosyalar temizlensin diye işin iptal edilip bitmesini bekle, sonra kapat.
        _closingAfterCancel = true;
        await _vm.CancelAndWaitAsync();
        Close();
    }
}
