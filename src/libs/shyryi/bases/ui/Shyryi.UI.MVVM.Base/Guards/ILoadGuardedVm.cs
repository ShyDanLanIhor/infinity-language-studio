using Shyryi.UI.MVVM.Base.Guards.Loading;

namespace Shyryi.UI.MVVM.Base.Guards;

public interface ILoadGuardedVm :
    IGuardedVm<LoadAction>
{
    public IVmReadOnlyLoadGuard LoadGuard { get; }

    IVmReadOnlyGuard<LoadAction> IGuardedVm<LoadAction>.Guard => LoadGuard;
}
