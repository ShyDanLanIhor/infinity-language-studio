using System.ComponentModel;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.UI.MVVM.Base.Commands;
using Shyryi.UI.MVVM.Base.Guards;
using Shyryi.UI.MVVM.Base.States;

namespace Shyryi.UI.MVVM.Base;

public abstract class ReadOnlyDtoVmBase<TDto> :
    VmBase,
    ILoadableVm<TDto>
{
    private readonly object _loadLock = new();
    private TaskCompletionSource<IRunResult<TDto>>? _currentLoad;
    private TaskCompletionSource<IRunResult<TDto>>? _pendingLoad;

    private AsyncVmCommand? _loadCommand;

    public virtual TDto? Dto => VmState is VmLoadedState<TDto> loaded ? loaded.Dto : default;

    public AsyncVmCommand LoadCommand => _loadCommand ??= RegisterCommand(new AsyncVmCommand(() => LoadAsync(), () => !VmState.IsBusy));

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName == nameof(VmState))
            OnPropertyChanged(nameof(Dto));
    }

    public Task<IRunResult<TDto>> LoadAsync(CancellationToken cancellationToken = default)
    {
        var task = GetOrStartLoad(cancellationToken);
        return task.WaitAsync(cancellationToken);
    }

    public virtual OutcomeStruct SetDto(TDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (VmState.IsBusy)
            return OutcomeStruct.Failure(); // TODO: validation-message — "VM is busy"

        return TransitionTo(new VmLoadedState<TDto>(dto));
    }

    async Task<IRunOutcome> ILoadableVm.LoadAsync(CancellationToken cancellationToken)
        => await LoadAsync(cancellationToken);

    private Task<IRunResult<TDto>> GetOrStartLoad(CancellationToken cancellationToken)
    {
        TaskCompletionSource<IRunResult<TDto>>? starter = null;
        Task<IRunResult<TDto>> task;

        lock (_loadLock)
        {
            if (_currentLoad is null)
            {
                starter = NewTcs();
                _currentLoad = starter;
                task = starter.Task;
            }
            else
            {
                _pendingLoad ??= NewTcs();
                task = _pendingLoad.Task;
            }
        }

        if (starter is not null)
            _ = RunLoopAsync(starter, cancellationToken);

        return task;
    }

    private async Task RunLoopAsync(
        TaskCompletionSource<IRunResult<TDto>> currentTcs,
        CancellationToken firstCancellationToken)
    {
        var ct = firstCancellationToken;
        while (true)
        {
            IRunResult<TDto> result;
            try
            {
                result = await LoadCoreAsync(ct);
            }
            catch (Exception ex)
            {
                currentTcs.TrySetException(ex);
                lock (_loadLock)
                {
                    var pendingOnError = _pendingLoad;
                    _pendingLoad = null;
                    _currentLoad = null;
                    pendingOnError?.TrySetException(ex);
                }
                return;
            }

            currentTcs.TrySetResult(result);

            lock (_loadLock)
            {
                if (_pendingLoad is null)
                {
                    _currentLoad = null;
                    return;
                }

                _currentLoad = _pendingLoad;
                currentTcs = _pendingLoad;
                _pendingLoad = null;
            }

            ct = CancellationToken.None;
        }
    }

    private async Task<IRunResult<TDto>> LoadCoreAsync(CancellationToken cancellationToken)
    {
        if (VmState.IsBusy)
            return new FailureOutres<TDto>(); // TODO: validation-message — "VM is busy"

        if (this is ILoadGuardedVm guardedVm)
        {
            var guardingResult = guardedVm.LoadGuard.Check();
            if (guardingResult.IsFailed())
                return new FailureOutres<TDto>(guardingResult.Message);
        }

        var previousState = VmState;

        var toLoading = TransitionTo(new VmLoadingState());
        if (toLoading.IsFailed())
            return new FailureOutres<TDto>(toLoading.Message);

        var loadResult = await LoadInternalAsync(cancellationToken);
        if (loadResult.IsFailed())
        {
            TransitionTo(previousState);
            return loadResult;
        }

        var toLoaded = TransitionTo(new VmLoadedState<TDto>(loadResult.Value));
        if (toLoaded.IsFailed())
        {
            TransitionTo(previousState);
            return new FailureOutres<TDto>(toLoaded.Message);
        }

        return loadResult;
    }

    protected abstract Task<IRunResult<TDto>> LoadInternalAsync(CancellationToken cancellationToken);

    private static TaskCompletionSource<IRunResult<TDto>> NewTcs()
        => new(TaskCreationOptions.RunContinuationsAsynchronously);
}
