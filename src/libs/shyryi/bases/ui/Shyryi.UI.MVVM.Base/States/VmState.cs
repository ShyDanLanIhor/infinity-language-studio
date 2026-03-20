using Shyryi.Essentials.OutcomeResult.Impl;

namespace Shyryi.UI.MVVM.Base.States;

public abstract class VmState
{
    public virtual bool IsBusy => false;

    public virtual OutcomeStruct CanTransitionTo(VmState next) => OutcomeStruct.Success();
}
