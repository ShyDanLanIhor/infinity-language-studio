using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Queries;
using System.Numerics;

namespace Shyryi.Shared.Base.IServices.Infos;

public interface IProvidedNameEnumedIdInfoService<TDto, TId, TEnum> :
    IWebApiService
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoAll(EntityQuery<TDto, TId>.RetrieveInfoAll<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoByIds(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);

    public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> RetrieveAsProvidedNameEnumedIdInfoById(EntityQuery<TDto, TId>.RetrieveInfoById<NamedEnumedIdInfo<TId, TEnum>> request, CancellationToken cancellationToken = default);
}
