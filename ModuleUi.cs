
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Services;

namespace NightIsland.Modules;

internal static class ModuleUi
{
    private static IslandPalette _palette = new(
        Color.FromRgb(12, 12, 16),
        Color.FromRgb(63, 63, 76),
        Color.FromRgb(184, 162, 255),
        Color.FromRgb(55, 46, 76),
        Color.FromRgb(18, 18, 23),
        Color.FromRgb(29, 29, 36),
        Color.FromRgb(148, 148, 160));

    private static bool _lightTheme;

    private static Brush MainText =>
        _lightTheme
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

    private static Brush MutedText =>
        new SolidColorBrush(_palette.TextMuted);

    private static Brush Accent =>
        new SolidColorBrush(_palette.Accent);

    private static Brush CardBackground =>
        new SolidColorBrush(_palette.SurfaceRaised);

    private static Brush CardBorder =>
        new SolidColorBrush(_palette.Border);

    public static void SetPalette(IslandPalette palette, bool lightTheme)
    {
        _palette = palette;
        _lightTheme = lightTheme;
    }

    public static StackPanel Panel() => new()
    {
        Margin = new Thickness(22, 18, 22, 22)
    };

    public static TextBlock Heading(string text) => new()
    {
        Text = text,
        Foreground = MainText,
        FontSize = 21,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(0, 0, 0, 5)
    };

    public static TextBlock Subtitle(string text) => new()
    {
        Text = text,
        Foreground = MutedText,
        FontSize = 12,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 0, 0, 12)
    };

    public static Border InfoCard(
        string title,
        string description,
        string symbol)
    {
        var panel = new StackPanel();

        panel.Children.Add(new TextBlock
        {
            Text = symbol,
            FontSize = 19,
            Foreground = Accent,
            Margin = new Thickness(0, 0, 0, 9)
        });

        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 10,
            FontWeight = FontWeights.Bold,
            Foreground = MainText
        });

        panel.Children.Add(new TextBlock
        {
            Text = description,
            FontSize = 11,
            Foreground = MutedText,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 5, 0, 0)
        });

        return new Border
        {
            Background = CardBackground,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(13),
            Padding = new Thickness(13),
            Margin = new Thickness(0, 0, 9, 9),
            Child = panel
        };
    }

    public static (Border Card, TextBlock Value) MetricCard(
        string title,
        string value)
    {
        var panel = new StackPanel();

        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 10,
            Foreground = MutedText,
            FontWeight = FontWeights.SemiBold
        });

        var valueText = new TextBlock
        {
            Text = value,
            FontSize = 18,
            Foreground = MainText,
            Margin = new Thickness(0, 7, 0, 0)
        };

        panel.Children.Add(valueText);

        var card = new Border
        {
            Background = CardBackground,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(14),
            Margin = new Thickness(0, 8, 0, 0),
            Child = panel
        };

        return (card, valueText);
    }
}
