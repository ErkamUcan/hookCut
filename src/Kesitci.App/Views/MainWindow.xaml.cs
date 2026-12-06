using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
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
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.Step)) AnimateStepIn();
        };
    }

    /// <summary>
    /// Adım değişince yeni içerik kısa bir belirme ile gelir (220 ms, ease-out, 10 px yukarı kayarak).
    /// Seyrek bir geçiş olduğu için animasyon uygun; hiçbir zaman etkileşimi engellemez.
    /// </summary>
    private void AnimateStepIn()
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var duration = TimeSpan.FromMilliseconds(220);
        StepHost.BeginAnimation(OpacityProperty, new DoubleAnimation(0.0, 1.0, duration) { EasingFunction = ease });
        ((TranslateTransform)StepHost.RenderTransform).BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(10, 0, duration) { EasingFunction = ease });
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
