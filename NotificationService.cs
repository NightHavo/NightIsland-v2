using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace NightIsland.Services;

public sealed record IslandNotification(uint Id, string AppName, string Title, string Message, DateTimeOffset CreatedAt);

/// <summary>
/// Reads Windows toast notifications through UserNotificationListener.
/// Windows requires notification-listener access and, for desktop apps, package identity.
/// </summary>
public sealed class NotificationService
{
    public static NotificationService Shared { get; } = new();

    private UserNotificationListener? _listener;
    private UserNotificationListener Listener => _listener ??= UserNotificationListener.Current;
    private bool _started;

    public event Action<IslandNotification>? NotificationReceived;

    public async Task<UserNotificationListenerAccessStatus> RequestAccessAsync()
        => await Listener.RequestAccessAsync();

    public Task<UserNotificationListenerAccessStatus> GetAccessStatusAsync()
        => Task.FromResult(Listener.GetAccessStatus());

    public async Task<IReadOnlyList<IslandNotification>> GetRecentAsync()
    {
        var access = Listener.GetAccessStatus();
        if (access != UserNotificationListenerAccessStatus.Allowed)
            return Array.Empty<IslandNotification>();

        var notifications = await Listener.GetNotificationsAsync(NotificationKinds.Toast);
        return notifications
            .OrderByDescending(n => n.CreationTime)
            .Take(30)
            .Select(ToIslandNotification)
            .Where(n => n is not null)
            .Cast<IslandNotification>()
            .ToArray();
    }

    public async Task<UserNotificationListenerAccessStatus> StartAsync()
    {
        var access = Listener.GetAccessStatus();
        if (access != UserNotificationListenerAccessStatus.Allowed)
            return access;

        if (!_started)
        {
            Listener.NotificationChanged += OnNotificationChanged;
            _started = true;
        }
        await Task.CompletedTask;
        return access;
    }

    public void Stop()
    {
        if (!_started) return;
        Listener.NotificationChanged -= OnNotificationChanged;
        _started = false;
    }

    private async void OnNotificationChanged(UserNotificationListener sender, UserNotificationChangedEventArgs args)
    {
        if (args.ChangeKind != UserNotificationChangedKind.Added) return;
        try
        {
            var notification = await sender.GetNotificationAsync(args.UserNotificationId);
            var item = ToIslandNotification(notification);
            if (item is not null) NotificationReceived?.Invoke(item);
        }
        catch { }
    }

    private static IslandNotification? ToIslandNotification(UserNotification notification)
    {
        try
        {
            var binding = notification.Notification.Visual.GetBinding(KnownNotificationBindings.ToastGeneric);
            var parts = binding?.GetTextElements()?.Select(x => x.Text).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray()
                        ?? Array.Empty<string>();
            if (parts.Length == 0) return null;
            string app = notification.AppInfo?.DisplayInfo?.DisplayName ?? "Windows";
            return new IslandNotification(
                notification.Id,
                app,
                parts[0],
                parts.Length > 1 ? string.Join("\n", parts.Skip(1)) : string.Empty,
                notification.CreationTime);
        }
        catch { return null; }
    }
}
