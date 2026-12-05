namespace Kesitci.Core.Media;

/// <summary>Dikey (1080x1920) video için ön plan boyutu ve yatay kırpma (CROP_X) hesapları.</summary>
public static class CropMath
{
    public const int OutputWidth = 1080;
    public const int OutputHeight = 1920;

    /// <summary>
    /// Kullanılacak ön plan yüksekliği (FG_H). Kaynak çok darsa (ör. dikey video) ön plan genişliği
    /// 1080'den küçük kalmasın diye yükseltilir. Her zaman çift sayıdır.
    /// </summary>
    public static int EffectiveForegroundHeight(int sourceWidth, int sourceHeight, int foregroundHeight)
    {
        var h = foregroundHeight + foregroundHeight % 2;
        if (ForegroundWidth(sourceWidth, sourceHeight, h) >= OutputWidth) return h;

        h = (int)Math.Ceiling((double)OutputWidth * sourceHeight / sourceWidth);
        h += h % 2;
        while (ForegroundWidth(sourceWidth, sourceHeight, h) < OutputWidth) h += 2;
        return h;
    }

    /// <summary>ffmpeg'in "scale=-2:FG_H" ile vereceği genişlik (en yakın çift sayıya yuvarlanır).</summary>
    public static int ForegroundWidth(int sourceWidth, int sourceHeight, int foregroundHeight) =>
        (int)Math.Round((double)foregroundHeight * sourceWidth / (sourceHeight * 2.0), MidpointRounding.AwayFromZero) * 2;

    public static int MaxCropX(int foregroundWidth) => Math.Max(0, foregroundWidth - OutputWidth);

    /// <summary>CROP_X = clamp(yuzX * s - 540, 0, fgW - 1080), s = FG_H / kaynakYükseklik.</summary>
    public static int CropX(double faceX, int sourceWidth, int sourceHeight, int foregroundHeight)
    {
        var scale = (double)foregroundHeight / sourceHeight;
        var max = MaxCropX(ForegroundWidth(sourceWidth, sourceHeight, foregroundHeight));
        return Math.Clamp((int)Math.Round(faceX * scale - OutputWidth / 2.0), 0, max);
    }

    public static int CenterCropX(int sourceWidth, int sourceHeight, int foregroundHeight) =>
        CropX(sourceWidth / 2.0, sourceWidth, sourceHeight, foregroundHeight);
}
