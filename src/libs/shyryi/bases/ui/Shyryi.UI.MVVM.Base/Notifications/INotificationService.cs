namespace Shyryi.UI.MVVM.Base.Notifications;

// Port for toasts and similar non-blocking messages; implemented in the platform package.
public interface INotificationService
{
    public void Show(VmNotification notification);
}

public sealed record VmNotification(string Title, string Message, VmNotificationKind Kind = VmNotificationKind.Information);

public enum VmNotificationKind
{
    Information,
    Success,
    Warning,
    Error,
}
