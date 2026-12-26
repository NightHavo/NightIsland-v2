
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class FocusModule : IIslandModule
{
    public ModuleInfo Info =>
        new("focus", "Focus Mode", "Таймер концентрации", "◷");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);

        bool light = settings.Theme == "Standard";

        var mainText = light
            ? new SolidColorBrush(Color.FromRgb(30, 30, 40))
            : Brushes.White;

        var mutedText = new SolidColorBrush(palette.TextMuted);
        var accent = new SolidColorBrush(palette.Accent);

        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Время концентрации"));

        panel.Children.Add(ModuleUi.Subtitle(
            "25 минут работы без отвлечений."));

        var timerCard = new Border
        {
            Background = new SolidColorBrush(palette.SurfaceRaised),
            BorderBrush = new SolidColorBrush(palette.Border),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Padding = new Thickness(20),
            Margin = new Thickness(0, 25, 0, 15)
        };

        var timerContent = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center
        };

        var timerText = new TextBlock
        {
            Text = "25:00",
            FontSize = 54,
            FontWeight = FontWeights.SemiBold,
            Foreground = mainText,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 12, 0, 10)
        };

        var statusText = new TextBlock
        {
            Text = "Готов к работе",
            FontSize = 12,
            Foreground = mutedText,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 10)
        };

        timerContent.Children.Add(timerText);
        timerContent.Children.Add(statusText);
        timerCard.Child = timerContent;

        var startButton = new Button
        {
            Content = "Начать",
            Width = 130,
            Height = 38,
            Background = accent,
            Foreground = light ? Brushes.White : Brushes.Black,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(5)
        };

        var resetButton = new Button
        {
            Content = "Сбросить",
            Width = 110,
            Height = 38,
            Background = new SolidColorBrush(palette.SurfaceRaised),
            Foreground = mainText,
            BorderBrush = new SolidColorBrush(palette.Border),
            Margin = new Thickness(5)
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        buttons.Children.Add(startButton);
        buttons.Children.Add(resetButton);

        panel.Children.Add(timerCard);
        panel.Children.Add(buttons);

        int remainingSeconds = 25 * 60;
        bool running = false;

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        void UpdateDisplay()
        {
            timerText.Text = TimeSpan
                .FromSeconds(remainingSeconds)
                .ToString(@"mm\:ss");
        }

        timer.Tick += (_, _) =>
        {
            if (remainingSeconds > 0)
                remainingSeconds--;

            UpdateDisplay();

            if (remainingSeconds <= 0)
            {
                timer.Stop();
                running = false;

                startButton.Content = "Начать";
                statusText.Text = "Сессия завершена";
            }
        };

        startButton.Click += (_, _) =>
        {
            if (running)
            {
                timer.Stop();
                running = false;

                startButton.Content = "Продолжить";
                statusText.Text = "Пауза";
            }
            else
            {
                if (remainingSeconds <= 0)
                    return;

                timer.Start();
                running = true;

                startButton.Content = "Пауза";
                statusText.Text = "Идёт концентрация";
            }
        };

        resetButton.Click += (_, _) =>
        {
            timer.Stop();
            running = false;
            remainingSeconds = 25 * 60;

            UpdateDisplay();

            startButton.Content = "Начать";
            statusText.Text = "Готов к работе";
        };

        panel.Unloaded += (_, _) => timer.Stop();

        return panel;
    }
}
