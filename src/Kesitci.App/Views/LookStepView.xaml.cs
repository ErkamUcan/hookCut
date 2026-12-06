using System.Windows;
using System.Windows.Controls;

namespace Kesitci.App.Views;

public partial class LookStepView : UserControl
{
    public LookStepView() => InitializeComponent();

    /// <summary>Satırın metin kutusuna ya da bir kelimesine tıklanınca satır seçilir; önizleme o ana gider.</summary>
    private void LineItem_Activated(object sender, RoutedEventArgs e)
    {
        if (sender is ListBoxItem item && !item.IsSelected) item.IsSelected = true;
    }
}
