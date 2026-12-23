using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Extras.Patching.Impl;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Commands;
using Shyryi.Shared.Base.Queries;
using Shyryi.UI.MVVM.Base;
using Shyryi.UI.MVVM.Base.Drafts;
using Shyryi.UI.MVVM.Cqrs.Utils;

namespace Shyryi.UI.MVVM.Cqrs;

// Load, create, save and delete of one entity through EntityQuery/EntityCommand; editing happens in TDraft.
public class EditableEntityVm<TDto, TId, TDraft> :
    EditableDtoVmBase<TDto, TDraft>
    where TDto : class, IIdentifiable<TId>, new()
    where TId : notnull
    where TDraft : class, IDtoDraft<TDto>, IDtoDraftFactory<TDto, TDraft>
{
    private TId _entityId = default!;
    private bool _hasEntityId;
    private bool _isNew;

    public EditableEntityVm(ISender sender)
    {
        Sender = sender;
    }

    protected ISender Sender { get; }

    public TId EntityId
    {
        get => _entityId;
        set
        {
            _hasEntityId = true;
            _isNew = false;
            SetProperty(ref _entityId, value);
        }
    }

    public Task<IRunResult<TDto>> LoadAsync(TId id, CancellationToken cancellationToken = default)
    {
        EntityId = id;

        return LoadAsync(cancellationToken);
    }

    // The id is created on the client, so the saved entity can be reloaded by it (Create returns no id).
    public OutcomeStruct BeginCreate()
    {
        var dto = new TDto { Id = CreateNewId() };

        var setResult = SetDto(dto);
        if (setResult.IsFailed()) return setResult;

        EntityId = dto.Id;
        _isNew = true;

        return BeginEdit();
    }

    protected virtual TId CreateNewId()
    {
        if (typeof(TId) == typeof(Guid)) return (TId)(object)Guid.NewGuid();

        throw new NotSupportedException($"Override {nameof(CreateNewId)} to create ids of type '{typeof(TId).Name}'.");
    }

    protected override async Task<IRunResult<TDto>> LoadInternalAsync(CancellationToken cancellationToken)
    {
        if (!_hasEntityId) return new FailureOutres<TDto>($"{nameof(EntityId)} must be set before loading.");

        var result = await Sender.Send(new EntityQuery<TDto, TId>.RetrieveById(EntityId), cancellationToken);

        return result.RequireValue();
    }

    // A new entity is created whole. An existing one gets only the properties changed in the draft,
    // so what others changed in the meantime survives. Neither command returns the DTO, so the saved state is reloaded.
    protected override async Task<IRunResult<TDto>> SaveInternalAsync(TDto draft, CancellationToken cancellationToken)
    {
        var saveResult = _isNew
                       ? await Sender.Send(new EntityCommand<TDto, TId>.Create(draft), cancellationToken)
                       : await Sender.Send(CreatePatch(draft), cancellationToken);
        if (saveResult.IsFailed()) return saveResult.ToFailure<TDto>();

        EntityId = draft.Id;

        var reloadResult = await Sender.Send(new EntityQuery<TDto, TId>.RetrieveById(draft.Id), cancellationToken);

        return reloadResult.RequireValue();
    }

    private EntityCommand<TDto, TId>.Patch CreatePatch(TDto draft)
    {
        var changedProperties = Draft?.DirtyProperties ?? (IReadOnlyCollection<string>)Array.Empty<string>();

        return new EntityCommand<TDto, TId>.Patch(EntityId, ObjectPatch<TDto>.FromObject(draft, changedProperties));
    }

    protected override Task<IRunOutcome> DeleteInternalAsync(TDto dto, CancellationToken cancellationToken)
        => Sender.Send(new EntityCommand<TDto, TId>.DeleteById(dto.Id), cancellationToken);
}
