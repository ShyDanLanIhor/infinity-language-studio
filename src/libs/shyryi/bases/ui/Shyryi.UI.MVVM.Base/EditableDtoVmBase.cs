using System.ComponentModel;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Castle.DtoProxies;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.UI.MVVM.Base.Attributes;
using Shyryi.UI.MVVM.Base.States;

namespace Shyryi.UI.MVVM.Base;

public abstract class EditableDtoVmBase<TDto> :
    ReadOnlyDtoVmBase<TDto>
    where TDto : class, new()
{
    [NullableProvidedService]
    public IDtoProxyChainProvider<TDto>? DtoProxyChainProvider { get; init; }

    public override TDto? Dto => VmState switch
    {
        VmLoadedState<TDto> loaded => loaded.Dto,
        VmEditingState<TDto> editing => editing.Proxy.Draft,
        VmSavingState<TDto> saving => saving.Proxy.Draft,
        VmDeletingState<TDto> deleting => deleting.Dto,
        _ => base.Dto
    };

    public DtoProxy<TDto>? Proxy => VmState switch
    {
        VmEditingState<TDto> editing => editing.Proxy,
        VmSavingState<TDto> saving => saving.Proxy,
        _ => null
    };

    public TDto? Original => VmState switch
    {
        VmLoadedState<TDto> loaded => loaded.Dto,
        VmEditingState<TDto> editing => editing.Proxy.Original,
        VmSavingState<TDto> saving => saving.Proxy.Original,
        VmDeletingState<TDto> deleting => deleting.Dto,
        _ => default
    };

    public TDto? Draft => Proxy?.Draft;

    public IDtoChangeTracker<TDto>? ChangeTracker => Proxy?.FindNode<IDtoChangeTracker<TDto>>();

    public bool IsDirty => ChangeTracker?.IsDirty ?? false;

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName == nameof(VmState))
        {
            OnPropertyChanged(nameof(Proxy));
            OnPropertyChanged(nameof(Original));
            OnPropertyChanged(nameof(Draft));
            OnPropertyChanged(nameof(ChangeTracker));
            OnPropertyChanged(nameof(IsDirty));
        }
    }

    public override OutcomeStruct SetDto(TDto dto)
    {
        if (VmState is VmEditingState<TDto>)
            return OutcomeStruct.Failure(); // TODO: validation-message — "cannot set Dto while editing; cancel first"

        return base.SetDto(dto);
    }

    public OutcomeStruct BeginEdit()
    {
        if (VmState is not VmLoadedState<TDto> loaded)
            return OutcomeStruct.Failure(); // TODO: validation-message — "BeginEdit requires Loaded state"

        var standardChain = DtoProxyChainProvider?.Build(loaded.Dto);

        var chain = this is ICustomizesDtoProxyChain<TDto> customizer
            ? customizer.Customize(loaded.Dto, standardChain)
            : standardChain;

        var proxy = new DtoProxy<TDto>(loaded.Dto, chain);
        return TransitionTo(new VmEditingState<TDto>(proxy));
    }

    public OutcomeStruct CancelEdit()
    {
        if (VmState is not VmEditingState<TDto> editing)
            return OutcomeStruct.Failure(); // TODO: validation-message — "CancelEdit requires Editing state"

        return TransitionTo(new VmLoadedState<TDto>(editing.Proxy.Original));
    }

    public async Task<IRunResult<TDto>> SaveAsync(CancellationToken cancellationToken = default)
    {
        if (VmState is not VmEditingState<TDto> editing)
            return new FailureOutres<TDto>(); // TODO: validation-message — "SaveAsync requires Editing state"

        var toSaving = TransitionTo(new VmSavingState<TDto>(editing.Proxy));
        if (toSaving.IsFailed())
            return new FailureOutres<TDto>(toSaving.Message);

        var saveResult = await SaveInternalAsync(editing.Proxy.Draft, cancellationToken);
        if (saveResult.IsFailed())
        {
            TransitionTo(new VmEditingState<TDto>(editing.Proxy));
            return saveResult;
        }

        TransitionTo(new VmLoadedState<TDto>(saveResult.Value));
        return saveResult;
    }

    public async Task<IRunOutcome> DeleteAsync(CancellationToken cancellationToken = default)
    {
        TDto dto;
        VmState previousState;

        switch (VmState)
        {
            case VmLoadedState<TDto> loaded:
                dto = loaded.Dto;
                previousState = loaded;
                break;
            case VmEditingState<TDto> editing:
                dto = editing.Proxy.Original;
                previousState = editing;
                break;
            default:
                return FailureOutres.Empty(); // TODO: validation-message — "DeleteAsync requires Loaded or Editing state"
        }

        var toDeleting = TransitionTo(new VmDeletingState<TDto>(dto));
        if (toDeleting.IsFailed())
            return toDeleting;

        var deleteResult = await DeleteInternalAsync(dto, cancellationToken);
        if (deleteResult.IsFailed())
        {
            TransitionTo(previousState);
            return deleteResult;
        }

        TransitionTo(new VmIdleState());
        return SuccessOutres.Empty();
    }

    protected abstract Task<IRunResult<TDto>> SaveInternalAsync(TDto draft, CancellationToken cancellationToken);

    protected abstract Task<IRunOutcome> DeleteInternalAsync(TDto dto, CancellationToken cancellationToken);
}
