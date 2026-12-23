using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface INamableIdInfoService<TDto, TId> :
    IWebApiService
    where TDto : class
    where TId : notnull
{
    public Task<IRunResult<NamableIdInfo<TId>[]>> RetrieveAsNamableIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<NamableIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamableIdInfo<TId>[]>> RetrieveAsNamableIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamableIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamableIdInfo<TId>?>> RetrieveAsNamableIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<NamableIdInfo<TId>> request, CancellationToken cancellationToken = default);
}
