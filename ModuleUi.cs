using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NightIsland.Modules;

internal static class ModuleUi
{
    public static StackPanel Panel() => new() { Margin = new Thickness(22, 18, 22, 22) };
    public static TextBlock Heading(string text) => new() { Text = text, Foreground = Brushes.White, FontSize = 21, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,0,0,5) };
    public static TextBlock Subtitle(string text) => new() { Text = text, Foreground = new SolidColorBrush(Color.FromRgb(145,145,155)), FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) };
    public static Border InfoCard(string title, string description, string symbol)
    {
        var p = new StackPanel();
        p.Children.Add(new TextBlock { Text = symbol, FontSize = 19, Foreground = new SolidColorBrush(Color.FromRgb(184,162,255)), Margin = new Thickness(0,0,0,9) });
        p.Children.Add(new TextBlock { Text = title, FontSize = 10, FontWeight = FontWeights.Bold, Foreground = Brushes.White });
        p.Children.Add(new TextBlock { Text = description, FontSize = 11, Foreground = new SolidColorBrush(Color.FromRgb(145,145,155)), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,5,0,0) });
        return new Border { Background = new SolidColorBrush(Color.FromRgb(25,25,30)), BorderBrush = new SolidColorBrush(Color.FromRgb(48,48,57)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(13), Padding = new Thickness(13), Margin = new Thickness(0,0,9,9), Child = p };
    }
    public static (Border Card, TextBlock Value) MetricCard(string title, string value)
    {
        var p = new StackPanel();
        p.Children.Add(new TextBlock { Text = title, FontSize = 10, Foreground = new SolidColorBrush(Color.FromRgb(145,145,155)), FontWeight = FontWeights.SemiBold });
        var v = new TextBlock { Text = value, FontSize = 18, Foreground = Brushes.White, Margin = new Thickness(0,7,0,0) };
        p.Children.Add(v);
        return (new Border { Background = new SolidColorBrush(Color.FromRgb(25,25,30)), BorderBrush = new SolidColorBrush(Color.FromRgb(48,48,57)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(14), Margin = new Thickness(0,8,0,0), Child = p }, v);
    }
}
