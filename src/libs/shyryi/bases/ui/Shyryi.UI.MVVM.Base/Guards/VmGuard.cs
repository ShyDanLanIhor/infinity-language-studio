using Shyryi.Essentials.OutcomeResult.Impl;

namespace Shyryi.UI.MVVM.Base.Guards;

public abstract class VmGuard<TAction> :
    IVmReadOnlyGuard<TAction>
{
    private readonly VmGuard<TAction>? _next;

    protected VmGuard(VmGuard<TAction>? next = null)
    {
        _next = next;
    }

    public OutcomeStruct Check()
    {
        var handledResult = DoCheck();
        if (handledResult.IsFailed()) return handledResult;

        if (_next is null) return OutcomeStruct.Success();

        return _next.Check();
    }

    protected abstract OutcomeStruct DoCheck();
}
