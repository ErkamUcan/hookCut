namespace Kesitci.Core.Media;

/// <summary>Logo, çerçeve ve abone animasyonu ayarları (kanal şablonu): bir kez ayarlanır, her videoda aynı gelir.</summary>
public sealed class LayerSettings
{
    public bool LogoEnabled { get; set; }

    /// <summary>Kullanıcının seçtiği logonun uygulama klasöründeki kopyası (asıl dosya taşınsa da çalışsın).</summary>
    public string? LogoFile { get; set; }
    public OverlayPosition LogoPosition { get; set; } = OverlayPosition.TopRight;
    public int LogoSize { get; set; } = 22;
    public int LogoOpacity { get; set; } = 90;

    public bool FrameEnabled { get; set; }
    public string FrameKey { get; set; } = "ince-beyaz";
    public string? CustomFrameFile { get; set; }

    public bool SubscribeEnabled { get; set; }
    public string SubscribeStyle { get; set; } = "buton";
    public OverlayPosition SubscribePosition { get; set; } = OverlayPosition.TopCenter;
    public int SubscribeSize { get; set; } = 50;
    public SubscribeTiming SubscribeTiming { get; set; } = SubscribeTiming.Start;

    public LayerSettings Clone() => (LayerSettings)MemberwiseClone();

    public const int MinLogoSize = 8, MaxLogoSize = 45;
    public const int MinSubscribeSize = 25, MaxSubscribeSize = 80;
}

public enum SubscribeTiming { Start, End, Both }

public static class SubscribeSchedule
{
    public const double StartAt = 2.0;

    /// <summary>Animasyonun başlayacağı saniyeler. Kısa videoda sonda olan baştakiyle çakışmasın.</summary>
    public static IReadOnlyList<double> StartTimes(SubscribeTiming timing, double videoSeconds, double animationSeconds)
    {
        var end = Math.Max(0, videoSeconds - animationSeconds - 0.5);
        var times = timing switch
        {
            SubscribeTiming.Start => [Math.Min(StartAt, end)],
            SubscribeTiming.End => [end],
            _ => new List<double> { Math.Min(StartAt, end), end },
        };
        return times.Distinct().Where((t, i) => i == 0 || t - times[0] >= animationSeconds).ToList();
    }
}
