using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;
using System.Numerics;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface IEnumedIdInfoService<TDto, TId, TEnum> :
    IWebApiService
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> RetrieveAsEnumedIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<EnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> RetrieveAsEnumedIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<EnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<EnumedIdInfo<TId, TEnum>?>> RetrieveAsEnumedIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<EnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);
}
