namespace Shyryi.UI.MVVM.Base.Threading;

// Port to the UI thread of the concrete framework (Avalonia, MAUI, WPF...); implemented in the platform package.
public interface IUiDispatcher
{
    public bool CheckAccess();

    public void Post(Action action);
}
