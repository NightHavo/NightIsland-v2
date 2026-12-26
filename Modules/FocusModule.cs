
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using NightIsland.Core;

namespace NightIsland.Modules;

public sealed class FocusModule : IIslandModule
{
    public ModuleInfo Info =>
        new("focus", "Focus Mode", "Таймер концентрации", "◷");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var panel = ModuleUi.Panel();

        panel.Children.Add(ModuleUi.Heading("Время концентрации"));
        panel.Children.Add(ModuleUi.Subtitle(
            "25 минут работы без отвлечений."));

        var timerText = new TextBlock
        {
            Text = "25:00",
            FontSize = 54,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 35, 0, 10)
        };

        var statusText = new TextBlock
        {
            Text = "Готов к работе",
            FontSize = 12,
            Foreground = new SolidColorBrush(Color.FromRgb(155, 150, 165)),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 25)
        };

        var startButton = new Button
        {
            Content = "Начать",
            Width = 130,
            Height = 38,
            Background = new SolidColorBrush(Color.FromRgb(83, 65, 120)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            Margin = new Thickness(5)
        };

        var resetButton = new Button
        {
            Content = "Сбросить",
            Width = 110,
            Height = 38,
            Background = new SolidColorBrush(Color.FromRgb(35, 35, 43)),
            Foreground = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(65, 65, 75)),
            Margin = new Thickness(5)
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        buttons.Children.Add(startButton);
        buttons.Children.Add(resetButton);

        panel.Children.Add(timerText);
        panel.Children.Add(statusText);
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
