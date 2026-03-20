namespace Shyryi.UI.MVVM.Base.States;

public abstract class VmBusyState :
    VmState
{
    public sealed override bool IsBusy => true;
}
