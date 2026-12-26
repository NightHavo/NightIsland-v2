
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace NightIsland.Services;

public sealed record IslandNotification(
    uint Id,
    string AppName,
    string Title,
    string Message,
    DateTimeOffset CreatedAt);

/// <summary>
/// Reads Windows toast notifications through UserNotificationListener.
/// Requires notification-listener permission and package identity.
/// </summary>
public sealed class NotificationService
{
    public static NotificationService Shared { get; } = new();

    private UserNotificationListener? _listener;

    private UserNotificationListener Listener =>
        _listener ??= UserNotificationListener.Current;

    private bool _started;

    public event Action<IslandNotification>? NotificationReceived;

    public async Task<UserNotificationListenerAccessStatus> RequestAccessAsync()
    {
        return await Listener.RequestAccessAsync();
    }

    public Task<UserNotificationListenerAccessStatus> GetAccessStatusAsync()
    {
        return Task.FromResult(Listener.GetAccessStatus());
    }

    public async Task<IReadOnlyList<IslandNotification>> GetRecentAsync()
    {
        var access = Listener.GetAccessStatus();

        if (access != UserNotificationListenerAccessStatus.Allowed)
            return Array.Empty<IslandNotification>();

        var notifications = await Listener.GetNotificationsAsync(
            NotificationKinds.Toast);

        return notifications
            .OrderByDescending(n => n.CreationTime)
            .Take(30)
            .Select(ToIslandNotification)
            .Where(n => n is not null)
            .Cast<IslandNotification>()
            .ToArray();
    }

    public Task<UserNotificationListenerAccessStatus> StartAsync()
    {
        var access = Listener.GetAccessStatus();

        if (access != UserNotificationListenerAccessStatus.Allowed)
            return Task.FromResult(access);

        if (!_started)
        {
            Listener.NotificationChanged += OnNotificationChanged;
            _started = true;
        }

        return Task.FromResult(access);
    }

    public void Stop()
    {
        if (!_started)
            return;

        Listener.NotificationChanged -= OnNotificationChanged;
        _started = false;
    }

    private void OnNotificationChanged(
        UserNotificationListener sender,
        UserNotificationChangedEventArgs args)
    {
        if (args.ChangeKind != UserNotificationChangedKind.Added)
            return;

        try
        {
            var notification = sender.GetNotification(
                args.UserNotificationId);

            if (notification is null)
                return;

            var item = ToIslandNotification(notification);

            if (item is not null)
                NotificationReceived?.Invoke(item);
        }
        catch
        {
            // Ignore notifications that Windows cannot provide.
        }
    }

    private static IslandNotification? ToIslandNotification(
        UserNotification notification)
    {
        try
        {
            var binding = notification.Notification.Visual.GetBinding(
                KnownNotificationBindings.ToastGeneric);

            var parts = binding?
                .GetTextElements()
                .Select(x => x.Text)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray() ?? Array.Empty<string>();

            if (parts.Length == 0)
                return null;

            string appName =
                notification.AppInfo?.DisplayInfo?.DisplayName
                ?? "Windows";

            return new IslandNotification(
                notification.Id,
                appName,
                parts[0],
                parts.Length > 1
                    ? string.Join("\n", parts.Skip(1))
                    : string.Empty,
                notification.CreationTime);
        }
        catch
        {
            return null;
        }
    }
}
