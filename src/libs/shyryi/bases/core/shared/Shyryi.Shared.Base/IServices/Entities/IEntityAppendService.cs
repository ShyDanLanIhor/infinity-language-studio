using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Commands;

namespace Shyryi.Shared.Base.IServices.Entities;

public interface IEntityAppendService<TDto, TId> :
    IEntityReadService<TDto, TId>
    where TDto : class
    where TId : notnull
{
    public Task<IRunOutcome> Create(EntityCommand<TDto, TId>.Create request, CancellationToken cancellationToken = default);
}
