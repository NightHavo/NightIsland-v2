using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using NightIsland.Core;
using NightIsland.Services;

namespace NightIsland.Modules;

public sealed class FocusModule : IIslandModule
{
    public ModuleInfo Info => new("focus", "Фокус", "Таймер концентрации", "◷");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var accent = new SolidColorBrush(palette.Accent);
        var muted = new SolidColorBrush(palette.TextMuted);
        var main = settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        var surface = new SolidColorBrush(palette.SurfaceRaised);
        var border = new SolidColorBrush(palette.Border);
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Фокус"));
        panel.Children.Add(ModuleUi.Subtitle("Один спокойный отрезок работы за раз."));

        TimeSpan remaining = TimeSpan.FromMinutes(25);
        bool running = false;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        var time = new TextBlock { Text = "25:00", FontSize = 42, FontWeight = FontWeights.Light, Foreground = main, HorizontalAlignment = HorizontalAlignment.Center };
        var state = new TextBlock { Text = "ГОТОВ К СЕССИИ", FontSize = 9, FontWeight = FontWeights.Bold, Foreground = accent, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 9, 0, 17) };
        var progress = new ProgressBar { Minimum = 0, Maximum = 1500, Value = 0, Height = 5, Background = border, Foreground = accent, BorderThickness = new Thickness(0) };
        var start = new Button { Content = "Начать фокус", Background = new SolidColorBrush(palette.AccentSoft), BorderBrush = border, Foreground = main, Padding = new Thickness(18, 10, 18, 10), Margin = new Thickness(0, 19, 0, 0) };
        var reset = new Button { Content = "Сбросить", Background = surface, BorderBrush = border, Foreground = main, Margin = new Thickness(8, 19, 0, 0) };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        buttons.Children.Add(start); buttons.Children.Add(reset);
        var card = new Border { Background = new LinearGradientBrush(palette.SurfaceRaised, palette.Surface, 25), BorderBrush = border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(18), Padding = new Thickness(22), Margin = new Thickness(0, 4, 0, 12) };
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = "POMODORO  /  25 MIN", Foreground = muted, FontSize = 9, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 15) });
        content.Children.Add(time); content.Children.Add(state); content.Children.Add(progress); content.Children.Add(buttons); card.Child = content;
        panel.Children.Add(card);
        panel.Children.Add(ModuleUi.Subtitle("Когда таймер закончится, сделай небольшой перерыв. Длительность сессии — 25 минут."));

        void Render()
        {
            time.Text = $"{(int)remaining.TotalMinutes:00}:{remaining.Seconds:00}";
            progress.Value = 1500 - Math.Clamp(remaining.TotalSeconds, 0, 1500);
            start.Content = running ? "Пауза" : remaining == TimeSpan.FromMinutes(25) ? "Начать фокус" : "Продолжить";
        }
        timer.Tick += (_, _) =>
        {
            if (remaining > TimeSpan.Zero) remaining -= TimeSpan.FromSeconds(1);
            if (remaining <= TimeSpan.Zero)
            {
                remaining = TimeSpan.Zero; running = false; timer.Stop(); state.Text = "СЕССИЯ ЗАВЕРШЕНА · ВРЕМЯ ОТДОХНУТЬ";
            }
            Render();
        };
        start.Click += (_, _) =>
        {
            running = !running;
            if (running) { state.Text = "ИДЁТ ФОКУС-СЕССИЯ"; timer.Start(); }
            else { state.Text = "ПАУЗА"; timer.Stop(); }
            Render();
        };
        reset.Click += (_, _) => { timer.Stop(); running = false; remaining = TimeSpan.FromMinutes(25); state.Text = "ГОТОВ К СЕССИИ"; Render(); };
        panel.Unloaded += (_, _) => timer.Stop();
        Render();
        return panel;
    }
}
