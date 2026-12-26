using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NightIsland.Core;
using NightIsland.Services;
using Windows.UI.Notifications.Management;

namespace NightIsland.Modules;

public sealed class NotificationsModule : IIslandModule
{
    private readonly NotificationService _service = NotificationService.Shared;
    public ModuleInfo Info => new("notifications", "Уведомления", "Центр системных уведомлений", "◉");

    public UIElement CreateView(AppSettings settings, Action settingsChanged)
    {
        var palette = ThemeService.Get(settings);
        var text = settings.Theme == "Standard" ? new SolidColorBrush(Color.FromRgb(30, 30, 40)) : Brushes.White;
        var muted = new SolidColorBrush(palette.TextMuted);
        var accent = new SolidColorBrush(palette.Accent);
        var surface = new SolidColorBrush(palette.SurfaceRaised);
        var border = new SolidColorBrush(palette.Border);
        var panel = ModuleUi.Panel();
        panel.Children.Add(ModuleUi.Heading("Уведомления"));
        panel.Children.Add(ModuleUi.Subtitle("Системные уведомления Windows в одном месте."));

        var status = new TextBlock { Text = "Проверка доступа…", Foreground = muted, FontSize = 11, TextWrapping = TextWrapping.Wrap };
        var request = new Button { Content = "Разрешить доступ к уведомлениям", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 12, 0, 14), Background = new SolidColorBrush(palette.AccentSoft), BorderBrush = border, Foreground = text };
        var list = new StackPanel();
        panel.Children.Add(new Border { Background = surface, BorderBrush = border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Padding = new Thickness(14), Child = new StackPanel { Children = { status, request } } });
        panel.Children.Add(new TextBlock { Text = "ПОСЛЕДНИЕ УВЕДОМЛЕНИЯ", Foreground = accent, FontSize = 9, FontWeight = FontWeights.Bold, Margin = new Thickness(1, 15, 0, 8) });
        panel.Children.Add(list);

        void AddItem(IslandNotification item)
        {
            var body = new StackPanel();
            body.Children.Add(new TextBlock { Text = item.AppName.ToUpperInvariant(), Foreground = accent, FontSize = 8, FontWeight = FontWeights.Bold });
            body.Children.Add(new TextBlock { Text = item.Title, Foreground = text, FontSize = 12, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 5, 0, 0), TextWrapping = TextWrapping.Wrap });
            if (!string.IsNullOrWhiteSpace(item.Message))
                body.Children.Add(new TextBlock { Text = item.Message, Foreground = muted, FontSize = 10, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap, MaxHeight = 70 });
            body.Children.Add(new TextBlock { Text = item.CreatedAt.ToLocalTime().ToString("HH:mm"), Foreground = muted, FontSize = 9, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 7, 0, 0) });
            list.Children.Insert(0, new Border { Background = surface, BorderBrush = border, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13), Margin = new Thickness(0, 0, 0, 8), Child = body });
            while (list.Children.Count > 30) list.Children.RemoveAt(list.Children.Count - 1);
        }

        async Task LoadAsync()
        {
            try
            {
                var access = await _service.GetAccessStatusAsync();
                if (access != UserNotificationListenerAccessStatus.Allowed)
                {
                    status.Text = "Доступ не предоставлен. Для чтения уведомлений Windows требуется разрешение пользователя и пакетная идентичность приложения (MSIX).";
                    request.IsEnabled = true;
                    return;
                }
                await _service.StartAsync();
                status.Text = "Доступ разрешён · новые уведомления будут появляться здесь.";
                request.Visibility = Visibility.Collapsed;
                var recent = await _service.GetRecentAsync();
                list.Children.Clear();
                foreach (var item in recent) AddItem(item);
                if (recent.Count == 0) list.Children.Add(new TextBlock { Text = "Пока нет уведомлений.", Foreground = muted, FontSize = 11, Margin = new Thickness(0, 5, 0, 0) });
            }
            catch
            {
                status.Text = "Не удалось подключиться к службе уведомлений Windows.";
            }
        }

        request.Click += async (_, _) =>
        {
            request.IsEnabled = false;
            try
            {
                var access = await _service.RequestAccessAsync();
                if (access == UserNotificationListenerAccessStatus.Allowed)
                {
                    status.Text = "Разрешение получено.";
                    await _service.StartAsync();
                    request.Visibility = Visibility.Collapsed;
                    var recent = await _service.GetRecentAsync();
                    foreach (var item in recent) AddItem(item);
                }
                else status.Text = "Windows не предоставила доступ. Проверь разрешения приложения.";
            }
            catch { status.Text = "Windows не разрешила подключить перехват уведомлений. Для desktop-приложения может потребоваться установка MSIX-пакета."; }
            finally { request.IsEnabled = true; }
        };

        _service.NotificationReceived += item => panel.Dispatcher.BeginInvoke(new Action(() => AddItem(item)));
        _ = LoadAsync();
        return panel;
    }
}
