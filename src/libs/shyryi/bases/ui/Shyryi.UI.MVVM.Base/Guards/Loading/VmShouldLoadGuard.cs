using Shyryi.Essentials.OutcomeResult.Impl;

namespace Shyryi.UI.MVVM.Base.Guards.Loading;

public class VmShouldLoadGuard :
    VmLoadGuard
{
    public VmShouldLoadGuard(VmLoadGuard? next = null) : base(next)
    {
    }

    protected override OutcomeStruct DoCheck() => OutcomeStruct.Success();
}
