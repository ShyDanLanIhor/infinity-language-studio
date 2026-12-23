using Avalonia.Threading;
using Shyryi.UI.MVVM.Base.Threading;

namespace Shyryi.UI.MVVM.Avalonia.Threading;

public sealed class AvaloniaUiDispatcher :
    IUiDispatcher
{
    public bool CheckAccess() => Dispatcher.UIThread.CheckAccess();

    public void Post(Action action) => Dispatcher.UIThread.Post(action);
}
