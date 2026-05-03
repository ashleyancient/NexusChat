using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NexusChat.Converters;

public sealed class MessageAlignmentConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var outgoing = value is bool b && b;
        return outgoing ? HorizontalAlignment.Right : HorizontalAlignment.Left;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class MessageBackgroundConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var outgoing = value is bool b && b;
        var key = outgoing ? "BubbleOutBrush" : "BubbleInBrush";
        var resource = Application.Current.TryFindResource(key);
        return resource ?? DependencyProperty.UnsetValue;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
