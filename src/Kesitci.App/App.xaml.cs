using System.Windows;
using System.Windows.Threading;
using Kesitci.App.Services;
using Kesitci.App.ViewModels;
using Kesitci.App.Views;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Infrastructure;
using Kesitci.Core.Media;
using Kesitci.Core.Subtitles;
using Microsoft.Extensions.DependencyInjection;

namespace Kesitci.App;

public partial class App : Application
{
    private ServiceProvider? _services;
    private bool _transcriberMode;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Yazıya dökme ayrı işlemde: pencere açmadan çalışıp çıkar (bkz. WhisperCli).
        // Geçici dosyaları temizleme vb. yapılmamalı; ana uygulamanın dosyalarıyla çalışıyor.
        if (e.Args.Length > 0 && e.Args[0] == WhisperCli.Command)
        {
            _transcriberMode = true;
            var code = Task.Run(() => WhisperCli.RunAsync(e.Args)).GetAwaiter().GetResult();
            Shutdown(code);
            return;
        }

        // Eski adla (Kesitçi) kalan veriler yeni ada taşınır; log klasörü de onun içinde olduğu için önce bu.
        AppPaths.MigrateFromOldName();
        var log = new FileLog(AppPaths.LogsDir);
        log.Info("HookCut başladı.");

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
        services.AddSingleton<SubtitleTerms>();
        services.AddSingleton<ITranscriptionService>(sp => new TranscriptionService(sp.GetRequiredService<IToolLocator>(),
            sp.GetRequiredService<ProcessRunner>(), sp.GetRequiredService<SubtitleTerms>(), sp.GetRequiredService<IAppLog>(),
            Environment.ProcessPath!));
        services.AddSingleton<UiService>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        _services = services.BuildServiceProvider();

        var settings = _services.GetRequiredService<SettingsService>();
        settings.Load();
        Strings.Language = settings.Current.UiLanguage == "en" ? UiLanguage.English : UiLanguage.Turkish;
        _services.GetRequiredService<SubtitleTerms>().EnsureFiles();
        TempFiles.Clean();

        var window = _services.GetRequiredService<MainWindow>();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (!_transcriberMode) TempFiles.Clean();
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
