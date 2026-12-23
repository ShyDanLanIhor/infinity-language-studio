using System.Windows.Input;

namespace Shyryi.UI.MVVM.Base.Commands;

public interface IVmCommand :
    ICommand
{
    public void RaiseCanExecuteChanged();
}
