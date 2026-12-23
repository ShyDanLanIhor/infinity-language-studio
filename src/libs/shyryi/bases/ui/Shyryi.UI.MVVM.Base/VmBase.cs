using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.UI.MVVM.Base.Attributes;
using Shyryi.UI.MVVM.Base.Commands;
using Shyryi.UI.MVVM.Base.States;
using Shyryi.UI.MVVM.Base.Threading;
using System.ComponentModel;

namespace Shyryi.UI.MVVM.Base;

public abstract class VmBase :
    ObservableBase
{
    private readonly List<IVmCommand> _commands = new();

    private VmState _vmState;

    protected VmBase(VmState initialState)
    {
        _vmState = initialState;
    }

    protected VmBase() : this(new VmIdleState())
    {
    }

    // Set by VmFactory when the platform registers a dispatcher; without it notifications are raised on the calling thread.
    [NullableProvidedService]
    public IUiDispatcher? UiDispatcher { get; init; }

    public VmState VmState
    {
        get => _vmState;
        private set
        {
            if (SetProperty(ref _vmState, value))
            {
                InvalidateCommands();
            }
        }
    }

    protected OutcomeStruct TransitionTo(VmState newState)
    {
        var canTransition = _vmState.CanTransitionTo(newState);
        if (canTransition.IsFailed()) return canTransition;

        VmState = newState;
        return OutcomeStruct.Success();
    }

    // Registered commands re-evaluate CanExecute on every state change.
    protected TCommand RegisterCommand<TCommand>(TCommand command)
        where TCommand : IVmCommand
    {
        _commands.Add(command);

        return command;
    }

    protected void InvalidateCommands() => RunOnUiThread(() =>
    {
        foreach (var command in _commands)
        {
            command.RaiseCanExecuteChanged();
        }
    });

    // UI frameworks require change notifications on the UI thread; loads may finish on a background thread.
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        => RunOnUiThread(() => base.OnPropertyChanged(e));

    protected void RunOnUiThread(Action action)
    {
        var dispatcher = UiDispatcher;

        if (dispatcher is null || dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            dispatcher.Post(action);
        }
    }
}
