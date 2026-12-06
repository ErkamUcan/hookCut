using System.Text.RegularExpressions;

namespace Kesitci.Core.Text;

/// <summary>"13:39", "13.39", "1:02:10", "819" (saniye) gibi zamanları okur ve biçimler.</summary>
public static partial class TimeParser
{
    public static bool TryParse(string? text, out TimeSpan time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var parts = text.Trim().Split([':', '.']);
        if (parts.Length > 3 || parts.Any(p => p.Length == 0 || !p.All(char.IsAsciiDigit) || p.Length > 6)) return false;

        var numbers = parts.Select(int.Parse).ToArray();
        int hours = 0, minutes = 0, seconds;
        switch (numbers.Length)
        {
            case 1:
                seconds = numbers[0];
                break;
            case 2:
                (minutes, seconds) = (numbers[0], numbers[1]);
                if (seconds >= 60) return false;
                break;
            default:
                (hours, minutes, seconds) = (numbers[0], numbers[1], numbers[2]);
                if (minutes >= 60 || seconds >= 60) return false;
                break;
        }

        time = new TimeSpan(hours, minutes, seconds);
        return true;
    }

    /// <summary>
    /// −/+ tuşları için: zamanı verilen saniye kadar kaydırıp biçimler. Boş ya da okunamayan metin 0 sayılır,
    /// sonuç 0'ın altına inmez.
    /// </summary>
    public static string Shift(string? text, int deltaSeconds)
    {
        TryParse(text, out var time);
        var shifted = time + TimeSpan.FromSeconds(deltaSeconds);
        return Format(shifted < TimeSpan.Zero ? TimeSpan.Zero : shifted);
    }

    /// <summary>"13:39-14:39" ya da "13:39 - 14:39" gibi bir aralığı iki parçaya böler.</summary>
    public static bool TrySplitRange(string? text, out string start, out string end)
    {
        start = end = "";
        if (text is null) return false;

        var match = RangeRegex().Match(text);
        if (!match.Success) return false;
        if (!TryParse(match.Groups[1].Value, out _) || !TryParse(match.Groups[2].Value, out _)) return false;

        start = match.Groups[1].Value;
        end = match.Groups[2].Value;
        return true;
    }

    /// <summary>Saat yoksa "13:39", varsa "1:02:10".</summary>
    public static string Format(TimeSpan time) =>
        time.TotalHours >= 1
            ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
            : $"{time.Minutes}:{time.Seconds:00}";

    /// <summary>Klasör kodunda kullanılan iki noktasız hali: 13:39 → 1339, 1:02:10 → 10210.</summary>
    public static string ToCode(TimeSpan time) => Format(time).Replace(":", "");

    /// <summary>
    /// Kodu zamana geri çevirir: 1339 → 13:39, 10210 → 1:02:10. Bir saatten kısa zamanların kodu en fazla
    /// 4 haneli, uzun olanlarınki en az 5 haneli olduğu için belirsizlik yoktur.
    /// </summary>
    public static bool TryParseCode(string? code, out TimeSpan time)
    {
        time = default;
        if (string.IsNullOrEmpty(code) || code.Length < 3 || !code.All(char.IsAsciiDigit)) return false;

        var seconds = int.Parse(code[^2..]);
        var rest = code[..^2];
        int hours = 0, minutes;
        if (rest.Length <= 2)
            minutes = int.Parse(rest);
        else
        {
            minutes = int.Parse(rest[^2..]);
            hours = int.Parse(rest[..^2]);
        }

        if (seconds >= 60 || minutes >= 60) return false;
        time = new TimeSpan(hours, minutes, seconds);
        return ToCode(time) == code;
    }

    [GeneratedRegex(@"^\s*([\d:.]+)\s*[-–—]\s*([\d:.]+)\s*$")]
    private static partial Regex RangeRegex();
}
