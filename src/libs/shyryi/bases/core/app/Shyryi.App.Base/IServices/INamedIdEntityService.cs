using Shyryi.App.Base.Attributes;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;

namespace Shyryi.App.Base.IServices;

public interface INamedIdEntityService<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyIdInfo<TId> :
        IIdEntityService<TContext>
        where TId : notnull
    {
        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoAll();

        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoByIds(IdsRequest<TId> request);

        [ServiceProxyHttpMethod(Verb = Enums.HttpVerb.Get)]
        public Task<IRunResult<NamedIdInfo<TId>?>> RetrieveAsNamedIdInfoById(IdRequest<TId> request);
    }

    public interface Readonly<TDto, TId> :
        ReadonlyIdInfo<TId>,
        IEntityService<TContext>.Readonly<TDto, TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface AppendOnly<TDto, TId> :
        Readonly<TDto, TId>,
        IEntityService<TContext>.AppendOnly<TDto, TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface Crud<TDto, TId> :
        AppendOnly<TDto, TId>,
        IEntityService<TContext>.Crud<TDto, TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {

    }
}
