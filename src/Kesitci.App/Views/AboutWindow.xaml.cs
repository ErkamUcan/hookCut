using System.Reflection;
using System.Windows;
using Kesitci.Core;

namespace Kesitci.App.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        VersionText.Text = string.Format(Strings.AboutVersion, version is null ? "1.0" : $"{version.Major}.{version.Minor}");
    }
}
