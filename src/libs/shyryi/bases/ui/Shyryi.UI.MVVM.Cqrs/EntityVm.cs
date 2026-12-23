using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Queries;
using Shyryi.UI.MVVM.Base;
using Shyryi.UI.MVVM.Cqrs.Utils;

namespace Shyryi.UI.MVVM.Cqrs;

// Read-only view of one entity, loaded by id through EntityQuery.RetrieveById.
public class EntityVm<TDto, TId> :
    ReadOnlyDtoVmBase<TDto>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    private TId _entityId = default!;
    private bool _hasEntityId;

    public EntityVm(ISender sender)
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
            SetProperty(ref _entityId, value);
        }
    }

    public Task<IRunResult<TDto>> LoadAsync(TId id, CancellationToken cancellationToken = default)
    {
        EntityId = id;

        return LoadAsync(cancellationToken);
    }

    protected override async Task<IRunResult<TDto>> LoadInternalAsync(CancellationToken cancellationToken)
    {
        if (!_hasEntityId) return new FailureOutres<TDto>($"{nameof(EntityId)} must be set before loading.");

        var result = await Sender.Send(new EntityQuery<TDto, TId>.RetrieveById(EntityId), cancellationToken);

        return result.RequireValue();
    }
}
