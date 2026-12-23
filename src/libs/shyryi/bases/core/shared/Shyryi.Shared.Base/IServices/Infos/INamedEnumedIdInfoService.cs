using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;
using System.Numerics;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface INamedEnumedIdInfoService<TDto, TId, TEnum> :
    IWebApiService
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsNamedEnumedIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsNamedEnumedIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> RetrieveAsNamedEnumedIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);
}
