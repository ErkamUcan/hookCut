using System.Windows.Controls;
using System.Windows.Input;
using Kesitci.App.ViewModels;

namespace Kesitci.App.Views;

public partial class FrameStepView : UserControl
{
    public FrameStepView() => InitializeComponent();

    private MainViewModel? Vm => DataContext as MainViewModel;

    // Yatay kareye tıklayınca ya da sürükleyince kadraj o noktaya ortalanır.
    private void HorizontalCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (Vm is not { IsIdle: true } vm) return;
        HorizontalCanvas.CaptureMouse();
        vm.CenterCropOn(e.GetPosition(HorizontalCanvas).X);
    }

    private void HorizontalCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (HorizontalCanvas.IsMouseCaptured && Vm is { IsIdle: true } vm)
            vm.CenterCropOn(e.GetPosition(HorizontalCanvas).X);
    }

    private void HorizontalCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) =>
        HorizontalCanvas.ReleaseMouseCapture();
}
