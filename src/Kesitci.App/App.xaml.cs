using System.Windows;
using System.Windows.Threading;
using Kesitci.App.Services;
using Kesitci.App.ViewModels;
using Kesitci.App.Views;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;
using Microsoft.Extensions.DependencyInjection;

namespace Kesitci.App;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var log = new FileLog(AppPaths.LogsDir);
        log.Info("Kesitçi başladı.");

        DispatcherUnhandledException += (_, args) => OnUnhandled(log, args);

        var services = new ServiceCollection();
        services.AddSingleton<IAppLog>(log);
        services.AddSingleton<SettingsService>();
        services.AddSingleton<ProcessRunner>();
        services.AddSingleton<IToolLocator, ToolLocator>();
        services.AddSingleton<IDownloadService, DownloadService>();
        services.AddSingleton<IMediaProbe, MediaProbe>();
        services.AddSingleton<IVerticalRenderService, VerticalRenderService>();
        services.AddSingleton<IClipFolderService, ClipFolderService>();
        services.AddSingleton<IToolInstaller, ToolInstaller>();
        services.AddSingleton<ILocalCutService, LocalCutService>();
        services.AddSingleton<UiService>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        _services = services.BuildServiceProvider();

        _services.GetRequiredService<SettingsService>().Load();
        TempFiles.Clean();

        var window = _services.GetRequiredService<MainWindow>();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        TempFiles.Clean();
        _services?.Dispose();
        base.OnExit(e);
    }

    private static void OnUnhandled(IAppLog log, DispatcherUnhandledExceptionEventArgs args)
    {
        log.Error("Beklenmeyen hata", args.Exception);
        MessageBox.Show(Strings.UnexpectedError, Strings.AppName, MessageBoxButton.OK, MessageBoxImage.Warning);
        args.Handled = true;
    }
}
