using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface IIdInfoService<TDto, TId> :
    IWebApiService
    where TDto : class
    where TId : notnull
{
    public Task<IRunResult<IdInfo<TId>[]>> RetrieveAsIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<IdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<IdInfo<TId>[]>> RetrieveAsIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<IdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<IdInfo<TId>?>> RetrieveAsIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<IdInfo<TId>> request, CancellationToken cancellationToken = default);
}
