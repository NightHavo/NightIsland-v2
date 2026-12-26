using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class QuickLauncherModule : IIslandModule
{
    public ModuleInfo Info => new("launcher", "Запуск", "Быстрый запуск приложений и ссылок", "↗");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var main = settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        var muted = new SolidColorBrush(palette.TextMuted);
        var surface = new SolidColorBrush(palette.SurfaceRaised);
        var border = new SolidColorBrush(palette.Border);
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Быстрый запуск"));
        panel.Children.Add(ModuleUi.Subtitle("Открой приложение, папку или веб-адрес без поиска по меню."));
        var card = new Border { Background = surface, BorderBrush = border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(16), Padding = new Thickness(16), Margin = new Thickness(0, 4, 0, 12) };
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = "ПУТЬ ИЛИ АДРЕС", Foreground = muted, FontSize = 9, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 8) });
        var input = new TextBox { Height = 38, FontSize = 12, VerticalContentAlignment = VerticalAlignment.Center, ToolTip = "Например: notepad.exe или https://example.com" };
        var launch = new Button { Content = "Открыть  ↗", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 12, 0, 0), Background = new SolidColorBrush(palette.AccentSoft), BorderBrush = border, Foreground = main };
        var result = new TextBlock { Text = "Поддерживаются приложения, папки и ссылки.", Foreground = muted, FontSize = 10, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 11, 0, 0) };
        void Run()
        {
            string value = input.Text.Trim();
            if (string.IsNullOrWhiteSpace(value)) { result.Text = "Сначала укажи путь или адрес."; return; }
            try
            {
                Process.Start(new ProcessStartInfo(value) { UseShellExecute = true });
                result.Text = "Команда передана Windows.";
            }
            catch (Exception ex) { result.Text = "Не удалось открыть: " + ex.Message; }
        }
        launch.Click += (_, _) => Run();
        input.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) Run(); };
        stack.Children.Add(input); stack.Children.Add(launch); stack.Children.Add(result); card.Child = stack;
        panel.Children.Add(card);
        return panel;
    }
}
