using System.ComponentModel;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.UI.MVVM.Base.Commands;
using Shyryi.UI.MVVM.Base.Drafts;
using Shyryi.UI.MVVM.Base.States;

namespace Shyryi.UI.MVVM.Base;

// Editing goes through TDraft (generated from [DtoDraft]); Dto and Original keep the last loaded or saved value.
public abstract class EditableDtoVmBase<TDto, TDraft> :
    ReadOnlyDtoVmBase<TDto>
    where TDto : class
    where TDraft : class, IDtoDraft<TDto>, IDtoDraftFactory<TDto, TDraft>
{
    private TDraft? _observedDraft;

    private VmCommand? _beginEditCommand;
    private VmCommand? _cancelEditCommand;
    private AsyncVmCommand? _saveCommand;
    private AsyncVmCommand? _deleteCommand;

    public override TDto? Dto => VmState switch
    {
        VmLoadedState<TDto> loaded => loaded.Dto,
        VmEditingState<TDto> editing => editing.Draft.Original,
        VmSavingState<TDto> saving => saving.Draft.Original,
        VmDeletingState<TDto> deleting => deleting.Dto,
        _ => base.Dto
    };

    public TDraft? Draft => VmState switch
    {
        VmEditingState<TDto> editing => (TDraft)editing.Draft,
        VmSavingState<TDto> saving => (TDraft)saving.Draft,
        _ => null
    };

    public TDto? Original => VmState switch
    {
        VmLoadedState<TDto> loaded => loaded.Dto,
        VmEditingState<TDto> editing => editing.Draft.Original,
        VmSavingState<TDto> saving => saving.Draft.Original,
        VmDeletingState<TDto> deleting => deleting.Dto,
        _ => default
    };

    public bool IsDirty => Draft?.IsDirty ?? false;

    public VmCommand BeginEditCommand => _beginEditCommand ??= RegisterCommand(new VmCommand(() => BeginEdit(), () => VmState is VmLoadedState<TDto>));

    public VmCommand CancelEditCommand => _cancelEditCommand ??= RegisterCommand(new VmCommand(() => CancelEdit(), () => VmState is VmEditingState<TDto>));

    public AsyncVmCommand SaveCommand => _saveCommand ??= RegisterCommand(new AsyncVmCommand(() => SaveAsync(), () => VmState is VmEditingState<TDto> && IsDirty));

    public AsyncVmCommand DeleteCommand => _deleteCommand ??= RegisterCommand(new AsyncVmCommand(() => DeleteAsync(), () => VmState is VmLoadedState<TDto> or VmEditingState<TDto>));

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(VmState))
        {
            ObserveDraft(Draft);

            OnPropertyChanged(nameof(Draft));
            OnPropertyChanged(nameof(Original));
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

        var draft = TDraft.Create(loaded.Dto);

        return TransitionTo(new VmEditingState<TDto>(draft));
    }

    public OutcomeStruct CancelEdit()
    {
        if (VmState is not VmEditingState<TDto> editing)
            return OutcomeStruct.Failure(); // TODO: validation-message — "CancelEdit requires Editing state"

        return TransitionTo(new VmLoadedState<TDto>(editing.Draft.Original));
    }

    public async Task<IRunResult<TDto>> SaveAsync(CancellationToken cancellationToken = default)
    {
        if (VmState is not VmEditingState<TDto> editing)
            return new FailureOutres<TDto>(); // TODO: validation-message — "SaveAsync requires Editing state"

        var toSaving = TransitionTo(new VmSavingState<TDto>(editing.Draft));
        if (toSaving.IsFailed())
            return new FailureOutres<TDto>(toSaving.Message);

        var saveResult = await SaveInternalAsync(editing.Draft.ToDto(), cancellationToken);
        if (saveResult.IsFailed())
        {
            TransitionTo(new VmEditingState<TDto>(editing.Draft));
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
                dto = editing.Draft.Original;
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

    // Field edits do not change VmState, so IsDirty and SaveCommand follow the draft directly.
    private void ObserveDraft(TDraft? draft)
    {
        if (ReferenceEquals(draft, _observedDraft)) return;

        if (_observedDraft is not null) _observedDraft.PropertyChanged -= OnDraftPropertyChanged;

        _observedDraft = draft;

        if (_observedDraft is not null) _observedDraft.PropertyChanged += OnDraftPropertyChanged;
    }

    private void OnDraftPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IDtoDraft<TDto>.IsDirty)) return;

        OnPropertyChanged(nameof(IsDirty));
        InvalidateCommands();
    }
}
