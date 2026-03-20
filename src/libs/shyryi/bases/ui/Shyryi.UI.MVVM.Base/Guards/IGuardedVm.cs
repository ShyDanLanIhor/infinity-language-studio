namespace Shyryi.UI.MVVM.Base.Guards;

public interface IGuardedVm<TAction>
{
    public IVmReadOnlyGuard<TAction> Guard { get; }
}
