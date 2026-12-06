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
        GitHubText.Text = AppInfo.GitHubUrl;
    }

    private void GitHub_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(AppInfo.GitHubUrl) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // Tarayıcı açılamadıysa adres zaten pencerede yazılı.
        }
    }
}
