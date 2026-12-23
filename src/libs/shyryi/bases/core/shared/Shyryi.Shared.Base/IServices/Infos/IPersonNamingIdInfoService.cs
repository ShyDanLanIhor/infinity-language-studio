using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface IPersonNamingIdInfoService<TDto, TId> :
    IWebApiService
    where TDto : class
    where TId : notnull
{
    public Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<PersonNamingIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<PersonNamingIdInfo<TId>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<PersonNamingIdInfo<TId>?>> RetrieveAsPersonNamingIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<PersonNamingIdInfo<TId>> request, CancellationToken cancellationToken = default);
}
