using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Threading;
using Shyryi.UI.MVVM.Base.Notifications;

namespace Shyryi.UI.MVVM.Avalonia.Notifications;

// Shows VmNotification as Avalonia toasts on the attached TopLevel (a desktop window or the mobile single view).
public sealed class AvaloniaNotificationService :
    INotificationService
{
    private readonly List<VmNotification> _pending = new();

    private WindowNotificationManager? _manager;

    // Call once the main TopLevel exists; notifications shown earlier are kept and displayed then.
    public void Attach(TopLevel topLevel)
    {
        ArgumentNullException.ThrowIfNull(topLevel);

        RunOnUiThread(() =>
        {
            _manager = new WindowNotificationManager(topLevel)
            {
                Position = NotificationPosition.BottomRight,
                MaxItems = 3,
            };

            foreach (var notification in _pending)
            {
                _manager.Show(ToAvaloniaNotification(notification));
            }

            _pending.Clear();
        });
    }

    public void Show(VmNotification notification)
    {
        ArgumentNullException.ThrowIfNull(notification);

        RunOnUiThread(() =>
        {
            if (_manager is null)
            {
                _pending.Add(notification);
                return;
            }

            _manager.Show(ToAvaloniaNotification(notification));
        });
    }

    private static Notification ToAvaloniaNotification(VmNotification notification)
        => new(notification.Title, notification.Message, notification.Kind switch
        {
            VmNotificationKind.Success => NotificationType.Success,
            VmNotificationKind.Warning => NotificationType.Warning,
            VmNotificationKind.Error => NotificationType.Error,
            _ => NotificationType.Information,
        });

    private static void RunOnUiThread(Action action)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            action();
        }
        else
        {
            Dispatcher.UIThread.Post(action);
        }
    }
}
