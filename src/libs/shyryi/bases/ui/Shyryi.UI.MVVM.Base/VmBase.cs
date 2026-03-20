using CommunityToolkit.Mvvm.ComponentModel;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.UI.MVVM.Base.States;

namespace Shyryi.UI.MVVM.Base;

public abstract class VmBase : ObservableObject
{
    private VmState _vmState;

    protected VmBase(VmState initialState)
    {
        _vmState = initialState;
    }

    protected VmBase() : this(new VmIdleState())
    {
    }

    public VmState VmState
    {
        get => _vmState;
        private set => SetProperty(ref _vmState, value);
    }

    protected OutcomeStruct TransitionTo(VmState newState)
    {
        var canTransition = _vmState.CanTransitionTo(newState);
        if (canTransition.IsFailed()) return canTransition;

        VmState = newState;
        return OutcomeStruct.Success();
    }
}
