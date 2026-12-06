using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Kesitci.App.ViewModels;

namespace Kesitci.App.Views;

public partial class LookStepView : UserControl
{
    private MainViewModel? _vm;

    public LookStepView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => Attach(DataContext as MainViewModel);
        Loaded += (_, _) => Attach(DataContext as MainViewModel);
    }

    private void Attach(MainViewModel? vm)
    {
        if (ReferenceEquals(vm, _vm)) return;
        if (_vm is not null) _vm.PropertyChanged -= OnVmPropertyChanged;
        _vm = vm;
        if (vm is not null) vm.PropertyChanged += OnVmPropertyChanged;
    }

    /// <summary>Oynatma klibi hazır olunca oynatır, kapatılınca durdurur.</summary>
    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainViewModel.LookPlaybackUri)) return;
        var uri = _vm!.LookPlaybackUri;
        Player.Stop();
        Player.Source = uri;
        if (uri is not null) Player.Play();
    }

    private void Player_MediaEnded(object sender, RoutedEventArgs e) => _vm?.StopPlayback();

    private void Player_MediaFailed(object? sender, ExceptionRoutedEventArgs e) => _vm?.StopPlayback();

    /// <summary>Satırın metin kutusuna ya da bir kelimesine tıklanınca satır seçilir; önizleme o ana gider.</summary>
    private void LineItem_Activated(object sender, RoutedEventArgs e)
    {
        if (sender is ListBoxItem item && !item.IsSelected) item.IsSelected = true;
    }
}
