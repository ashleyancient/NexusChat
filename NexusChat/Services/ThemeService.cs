using System;
using System.Windows;
using System.Windows.Media;

namespace NexusChat.Services;

public enum AppTheme
{
    Dark,
    Light
}

public sealed class ThemeService
{
    public static ThemeService Instance { get; } = new();

    public AppTheme CurrentTheme { get; private set; } = AppTheme.Dark;

    public event EventHandler<AppTheme>? ThemeChanged;

    public void Apply(AppTheme theme)
    {
        CurrentTheme = theme;
        var app = Application.Current;
        if (app == null) return;

        var resources = app.Resources;
        var palette = theme == AppTheme.Dark ? GetDarkPalette() : GetLightPalette();

        foreach (var (key, color) in palette)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            resources[key] = brush;
        }

        ThemeChanged?.Invoke(this, theme);
    }

    public void Toggle() => Apply(CurrentTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark);

    public void ApplyAccent(Color start, Color end)
    {
        var resources = Application.Current?.Resources;
        if (resources == null) return;

        var primary = new SolidColorBrush(start);
        primary.Freeze();
        var secondary = new SolidColorBrush(end);
        secondary.Freeze();

        resources["AccentBrush"] = primary;
        resources["AccentSecondaryBrush"] = secondary;

        var grad = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
            GradientStops = new GradientStopCollection
            {
                new GradientStop(start, 0),
                new GradientStop(end, 1)
            }
        };
        grad.Freeze();
        resources["AccentGradientBrush"] = grad;
    }

    private static (string key, Color color)[] GetDarkPalette() =>
    [
        ("PrimaryBrush", FromHex("#0F1117")),
        ("SurfaceBrush", FromHex("#1A1D27")),
        ("CardBrush", FromHex("#222639")),
        ("AccentBrush", FromHex("#7B61FF")),
        ("AccentSecondaryBrush", FromHex("#00D4FF")),
        ("DangerBrush", FromHex("#FF4757")),
        ("TextPrimaryBrush", FromHex("#E8EAED")),
        ("TextSecondaryBrush", FromHex("#8B8FA8")),
        ("BorderBrush", FromHex("#2C2F45")),
        ("OnlineBrush", FromHex("#2ED573")),
        ("BubbleOutBrush", FromHex("#3D2E6B")),
        ("BubbleInBrush", FromHex("#1E2235"))
    ];

    private static (string key, Color color)[] GetLightPalette() =>
    [
        ("PrimaryBrush", FromHex("#F5F7FB")),
        ("SurfaceBrush", FromHex("#FFFFFF")),
        ("CardBrush", FromHex("#EEF1F8")),
        ("AccentBrush", FromHex("#7B61FF")),
        ("AccentSecondaryBrush", FromHex("#00B7DF")),
        ("DangerBrush", FromHex("#E53935")),
        ("TextPrimaryBrush", FromHex("#11131A")),
        ("TextSecondaryBrush", FromHex("#5A6078")),
        ("BorderBrush", FromHex("#D6DAE6")),
        ("OnlineBrush", FromHex("#2ED573")),
        ("BubbleOutBrush", FromHex("#DCD0FF")),
        ("BubbleInBrush", FromHex("#FFFFFF"))
    ];

    private static Color FromHex(string hex) => (Color)ColorConverter.ConvertFromString(hex)!;
}
