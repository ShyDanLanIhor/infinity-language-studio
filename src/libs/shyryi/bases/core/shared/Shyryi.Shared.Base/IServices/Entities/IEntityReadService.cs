using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Queries;

namespace Shyryi.Shared.Base.IServices.Entities;

public interface IEntityReadService<TDto, TId> :
    IWebApiService
    where TDto : class
    where TId : notnull
{
    public Task<IRunResult<TDto[]>> RetrieveAll(EntityQuery<TDto, TId>.RetrieveAll request, CancellationToken cancellationToken = default);

    public Task<IRunResult<TId[]>> RetrieveAsIdsAll(EntityQuery<TDto, TId>.RetrieveAsIdsAll request, CancellationToken cancellationToken = default);

    public Task<IRunResult<TDto[]>> RetrieveByIds(EntityQuery<TDto, TId>.RetrieveByIds request, CancellationToken cancellationToken = default);

    public Task<IRunResult<TDto?>> RetrieveById(EntityQuery<TDto, TId>.RetrieveById request, CancellationToken cancellationToken = default);
}
