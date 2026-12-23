using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface INamedIdInfoService<TDto, TId> :
    IWebApiService
    where TDto : class
    where TId : notnull
{
    public Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<NamedIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedIdInfo<TId>?>> RetrieveAsNamedIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<NamedIdInfo<TId>> request, CancellationToken cancellationToken = default);
}
