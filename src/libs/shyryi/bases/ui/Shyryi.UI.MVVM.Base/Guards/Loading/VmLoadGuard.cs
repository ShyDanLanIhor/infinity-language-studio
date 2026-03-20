namespace Shyryi.UI.MVVM.Base.Guards.Loading;

public abstract class VmLoadGuard :
    VmGuard<LoadAction>,
    IVmReadOnlyLoadGuard
{
    protected VmLoadGuard(VmLoadGuard? next = null) : base(next)
    {
    }
}
