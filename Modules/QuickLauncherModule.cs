
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;

namespace NightIsland.Modules;

public sealed class QuickLauncherModule : IIslandModule
{
    public ModuleInfo Info =>
        new("launcher", "Quick Launcher", "Быстрый запуск", "⌘");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Quick Launcher"));
        panel.Children.Add(ModuleUi.Subtitle(
            "Запускай приложения, открывай сайты и файлы."));

        var input = new TextBox
        {
            Height = 42,
            Padding = new Thickness(12, 10, 12, 10),
            FontSize = 13,
            Foreground = Brushes.White,
            Background = new SolidColorBrush(Color.FromRgb(25, 25, 31)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(65, 65, 77)),
            CaretBrush = Brushes.White,
            ToolTip = "Название приложения, адрес сайта или путь к файлу"
        };

        panel.Children.Add(input);

        var status = new TextBlock
        {
            Text = "Например: notepad, calc или https://google.com",
            Foreground = new SolidColorBrush(Color.FromRgb(145, 145, 155)),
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
                if (Uri.TryCreate(target, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp ||
                     uri.Scheme == Uri.UriSchemeHttps))
                {
                    Process.Start(new ProcessStartInfo(target)
                    {
                        UseShellExecute = true
                    });
                }
                else
                {
                    Process.Start(new ProcessStartInfo(target)
                    {
                        UseShellExecute = true
                    });
                }

                status.Text = "Команда отправлена на запуск.";
            }
            catch
            {
                status.Text = "Не удалось открыть. Проверь название или путь.";
            }
        }

        var launchButton = new Button
        {
            Content = "Запустить",
            Height = 38,
            Width = 120,
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = new SolidColorBrush(Color.FromRgb(83, 65, 120)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(0, 0, 0, 20)
        };

        launchButton.Click += (_, _) => Launch(input.Text);
        input.KeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Enter)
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
                Background = new SolidColorBrush(Color.FromRgb(25, 25, 31)),
                Foreground = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(48, 48, 58))
            };

            string target = preset.Item2;
            button.Click += (_, _) => Launch(target);

            panel.Children.Add(button);
        }

        return panel;
    }
}
