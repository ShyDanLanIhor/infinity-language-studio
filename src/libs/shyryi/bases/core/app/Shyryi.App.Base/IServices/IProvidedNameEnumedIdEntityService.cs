using Shyryi.App.Base.Attributes;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;
using System.Numerics;

namespace Shyryi.App.Base.IServices;

public interface IProvidedNameEnumedIdEntityService<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyEnumedIdInfo<TId, TEnum> :
        IEnumedIdEntityService<TContext>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoAll();

        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoByIds(IdsRequest<TId> request);

        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> RetrieveAsProvidedNameEnumedIdInfoById(IdRequest<TId> request);
    }

    public interface Readonly<TDto, TId, TEnum> :
        ReadonlyEnumedIdInfo<TId, TEnum>,
        IEntityService<TContext>.Readonly<TDto, TId>
        where TDto : class
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
    }

    public interface AppendOnly<TDto, TId, TEnum> :
        Readonly<TDto, TId, TEnum>,
        IEntityService<TContext>.AppendOnly<TDto, TId>
        where TDto : class
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
    }

    public interface Crud<TDto, TId, TEnum> :
        AppendOnly<TDto, TId, TEnum>,
        IEntityService<TContext>.Crud<TDto, TId>
        where TDto : class, IIdentifiable<TId>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
    }
}