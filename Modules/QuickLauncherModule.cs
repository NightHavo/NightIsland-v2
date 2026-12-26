
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class QuickLauncherModule : IIslandModule
{
    public ModuleInfo Info =>
        new("launcher", "Quick Launcher", "Быстрый запуск", "⌘");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        bool light = settings.Theme == "Standard";

        Brush mainText = light
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

        Brush mutedText = new SolidColorBrush(palette.TextMuted);
        Brush accent = new SolidColorBrush(palette.Accent);
        Brush surface = new SolidColorBrush(palette.SurfaceRaised);
        Brush border = new SolidColorBrush(palette.Border);

        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Quick Launcher"));

        panel.Children.Add(ModuleUi.Subtitle(
            "Запускай приложения, открывай сайты и файлы."));

        var input = new TextBox
        {
            Height = 42,
            Padding = new Thickness(12, 10, 12, 10),
            FontSize = 13,
            Foreground = mainText,
            Background = surface,
            BorderBrush = border,
            BorderThickness = new Thickness(1),
            CaretBrush = accent,
            ToolTip = "Название приложения, адрес сайта или путь к файлу"
        };

        panel.Children.Add(input);

        var status = new TextBlock
        {
            Text = "Например: notepad, calc или https://google.com",
            Foreground = mutedText,
            FontSize = 11,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(2, 8, 0, 12)
        };

        panel.Children.Add(status);

        void Launch(string target)
        {
            target = target.Trim();

            if (string.IsNullOrWhiteSpace(target))
            {
                status.Text = "Сначала введи название или адрес.";
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(target)
                {
                    UseShellExecute = true
                });

                status.Text = "Команда отправлена на запуск.";
            }
            catch
            {
                status.Text =
                    "Не удалось открыть. Проверь название или путь.";
            }
        }

        var launchButton = new Button
        {
            Content = "Запустить",
            Height = 38,
            Width = 120,
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = accent,
            Foreground = light ? Brushes.White : Brushes.Black,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(0, 0, 0, 20)
        };

        launchButton.Click += (_, _) => Launch(input.Text);

        input.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter)
                Launch(input.Text);
        };

        panel.Children.Add(launchButton);

        panel.Children.Add(ModuleUi.Heading("Быстрый доступ"));

        var presets = new[]
        {
            ("Блокнот", "notepad"),
            ("Калькулятор", "calc"),
            ("Проводник", "explorer")
        };

        foreach (var preset in presets)
        {
            var button = new Button
            {
                Content = preset.Item1,
                Height = 36,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(12, 5, 12, 5),
                Margin = new Thickness(0, 4, 0, 4),
                Background = surface,
                Foreground = mainText,
                BorderBrush = border,
                BorderThickness = new Thickness(1)
            };

            string target = preset.Item2;

            button.Click += (_, _) => Launch(target);

            panel.Children.Add(button);
        }

        return panel;
    }
}
