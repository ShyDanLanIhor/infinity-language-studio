using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Commands;

namespace Shyryi.Shared.Base.IServices.Entities;

public interface IEntityCrudService<TDto, TId> :
    IEntityAppendService<TDto, TId>
    where TDto : class
    where TId : notnull
{
    public Task<IRunOutcome> Update(EntityCommand<TDto, TId>.Update request, CancellationToken cancellationToken = default);

    public Task<IRunOutcome> CreateOrUpdate(EntityCommand<TDto, TId>.CreateOrUpdate request, CancellationToken cancellationToken = default);

    public Task<IRunOutcome> DeleteById(EntityCommand<TDto, TId>.DeleteById request, CancellationToken cancellationToken = default);

    public Task<IRunOutcome> Patch(EntityCommand<TDto, TId>.Patch request, CancellationToken cancellationToken = default);
}
