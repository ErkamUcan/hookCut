using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kesitci.App.Services;
using Kesitci.Core;
using Kesitci.Core.Clips;
using Kesitci.Core.Media;

namespace Kesitci.App.ViewModels;

/// <summary>Adım 2: kadraj önizlemesi + kaydırıcı + dikey video üretimi.</summary>
public sealed partial class MainViewModel
{
    private VideoInfo? _sourceInfo;

    /// <summary>Kesit bu oturumda indirildiyse geri dönerken silinmesi önerilebilir; elle açılan klasörlere dokunulmaz.</summary>
    private bool _clipDownloadedThisSession;

    public double OutputWidth => CropMath.OutputWidth;
    public double OutputHeight => CropMath.OutputHeight;

    [ObservableProperty] private BitmapSource? _frameImage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ForegroundTop))]
    private int _foregroundHeight = 1400;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RightShadeWidth))]
    private int _foregroundWidth = 2488;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RightShadeWidth))]
    private int _maxCropX;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreviewLeft), nameof(RightShadeLeft), nameof(RightShadeWidth))]
    private double _cropX;

    public double ForegroundTop => (CropMath.OutputHeight - ForegroundHeight) / 2.0;
    public double PreviewLeft => -Math.Round(CropX);
    public double RightShadeLeft => Math.Round(CropX) + CropMath.OutputWidth;
    public double RightShadeWidth => Math.Max(0, ForegroundWidth - RightShadeLeft);

    [ObservableProperty] private string _frameNotice = Strings.Step2Hint;

    /// <summary>Kullanıcı yatay karede bir noktaya tıklayınca kadrajı oraya ortalar.</summary>
    public void CenterCropOn(double x) => CropX = Math.Clamp(x - CropMath.OutputWidth / 2.0, 0, MaxCropX);

    private Task EnterFrameStepAsync() => RunOperationAsync(PrepareFrameStepAsync);

    private async Task PrepareFrameStepAsync(CancellationToken ct)
    {
        var clip = _clip!;
        Step = Step.Frame;
        FrameImage = null;
        CreateProgress().Report(new(null, Strings.PreviewLoading));

        var info = await _probe.ProbeAsync(clip.HorizontalPath, ct);
        var framePath = TempFiles.NewPath(".png");
        await _probe.ExtractFrameAsync(clip.HorizontalPath, info.Duration / 2, framePath, ct);

        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad; // dosyayı kilitli tutma
        bitmap.UriSource = new Uri(framePath);
        bitmap.EndInit();
        bitmap.Freeze();

        _sourceInfo = info;
        FrameImage = bitmap;

        var height = CropMath.EffectiveForegroundHeight(info.Width, info.Height, _settings.Current.ForegroundHeight);
        SetGeometry(height);

        var settings = _settings.Current;
        FrameNotice = Strings.Step2Hint;
        if (clip.State.CropX is { } saved && clip.State.ForegroundHeight == height)
            CropX = Math.Clamp(saved, 0, MaxCropX);
        else if (settings.LastCropCenter is { } center && settings.LastCropLink == clip.SourceKey && clip.SourceKey.Length > 0)
        {
            // Aynı videodan önceki kesitte konuşmacı neredeyse büyük ihtimalle yine oradadır.
            CenterCropOn(center * ForegroundWidth);
            FrameNotice = Strings.Step2RememberedHint;
        }
        else
            CropX = CropMath.CenterCropX(info.Width, info.Height, height);
    }

    private void RememberCrop(Clip clip, int cropX)
    {
        var settings = _settings.Current.Clone();
        settings.LastCropLink = clip.SourceKey;
        settings.LastCropCenter = (cropX + CropMath.OutputWidth / 2.0) / ForegroundWidth;
        _settings.Save(settings);
    }

    private void SetGeometry(int foregroundHeight)
    {
        ForegroundHeight = foregroundHeight;
        ForegroundWidth = CropMath.ForegroundWidth(_sourceInfo!.Width, _sourceInfo.Height, foregroundHeight);
        MaxCropX = CropMath.MaxCropX(ForegroundWidth);
    }

    /// <summary>Ayarlardan yakınlık değişince kadrajın ortası aynı yerde kalacak şekilde yeniden hesaplar.</summary>
    private void ApplyForegroundHeight(int requested)
    {
        if (_sourceInfo is null) return;
        var centerRatio = (CropX + CropMath.OutputWidth / 2.0) / ForegroundWidth;
        SetGeometry(CropMath.EffectiveForegroundHeight(_sourceInfo.Width, _sourceInfo.Height, requested));
        CenterCropOn(centerRatio * ForegroundWidth);
    }

    /// <summary>Adım 2 → Adım 1: link ve dakikalar dolu kalır; az önce indirilen kesit sorularak silinebilir.</summary>
    [RelayCommand(CanExecute = nameof(IsIdle))]
    private void BackToClip()
    {
        var clip = _clip!;
        DiscardPreviewProxy(); // proxy üretimi kesiti okuyor olabilir; silmeden önce durdur
        if (_clipDownloadedThisSession)
        {
            var delete = _ui.AskYesNoCancel(string.Format(Strings.BackDeleteQuestion, Path.GetFileName(clip.Folder)));
            if (delete is null) return;
            if (delete == true)
            {
                _folders.DeleteFolder(clip.Folder);
                var settings = _settings.Current.Clone();
                if (settings.LastClipFolder == clip.Folder) settings.LastClipFolder = null;
                _settings.Save(settings);
            }
        }

        LinkText = clip.State.Link;
        LocalVideoPath = clip.State.SourceFile;
        StartText = clip.State.Start;
        EndText = clip.State.End;
        _clip = null;
        _sourceInfo = null;
        FrameImage = null;
        ErrorMessage = null;
        Step = Step.Clip;
    }

    private bool CanRender() => IsIdle && FrameImage is not null;

    partial void OnFrameImageChanged(BitmapSource? value)
    {
        RenderCommand.NotifyCanExecuteChanged();
        ContinueToLookCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanRender))]
    private Task Render()
    {
        var clip = _clip!;
        var output = Path.Combine(clip.Folder, Clip.VerticalFileName(clip.BaseName));
        if (File.Exists(output) && !_ui.Confirm(Strings.RenderOverwriteQuestion)) return Task.CompletedTask;

        var cropX = (int)Math.Round(CropX);
        StopPlayback();
        SaveSubtitlesIfDirty();
        SaveTextsIfDirty();
        var request = new RenderRequest(clip.HorizontalPath, output, _sourceInfo!, ForegroundHeight, cropX, BuildAss(), BuildLayers(),
            BuildTextAss());

        return RunOperationAsync(async ct =>
        {
            try
            {
                await _render.RenderAsync(request, CreateProgress(), ct);
            }
            catch (OperationCanceledException)
            {
                ShowInfo(Strings.RenderCanceled);
                throw;
            }

            clip.State.CropX = cropX;
            clip.State.ForegroundHeight = ForegroundHeight;
            clip.State.VerticalFile = Path.GetFileName(output);
            WriteSrt(clip);
            TrySaveClipState();
            RememberCrop(clip, cropX);
            EnterTextStep();
        });
    }
}
