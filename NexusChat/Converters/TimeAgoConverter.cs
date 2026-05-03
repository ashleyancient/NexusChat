using System;
using System.Globalization;
using System.Windows.Data;

namespace NexusChat.Converters;

public sealed class TimeAgoConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DateTime dt) return string.Empty;
        var now = DateTime.Now;
        var diff = now - dt;
        if (diff.TotalSeconds < 60) return "сейчас";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} мин";
        if (dt.Date == now.Date) return dt.ToString("HH:mm");
        if (dt.Date == now.Date.AddDays(-1)) return "вчера";
        if (diff.TotalDays < 7) return dt.ToString("dddd", new CultureInfo("ru-RU"));
        return dt.ToString("dd.MM");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class LastSeenConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DateTime dt) return string.Empty;
        var now = DateTime.Now;
        var diff = now - dt;
        if (diff.TotalMinutes < 1) return "был только что";
        if (diff.TotalMinutes < 60) return $"был {(int)diff.TotalMinutes} мин назад";
        if (dt.Date == now.Date) return $"был сегодня в {dt:HH:mm}";
        if (dt.Date == now.Date.AddDays(-1)) return $"был вчера в {dt:HH:mm}";
        return $"был {dt:dd.MM.yyyy}";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
