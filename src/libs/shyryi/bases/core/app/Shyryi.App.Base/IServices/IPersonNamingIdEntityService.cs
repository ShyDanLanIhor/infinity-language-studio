using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;

namespace Shyryi.App.Base.IServices;

public interface IPersonNamingIdEntityService<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyPersonNamingIdInfo<TId> :
        IIdEntityService<TContext>
        where TId : notnull
    {
        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoAll();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoByIds(IdsRequest<TId> request);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<PersonNamingIdInfo<TId>?>> RetrieveAsPersonNamingIdInfoById(IdRequest<TId> request);
    }

    public interface Readonly<TDto, TId> :
        ReadonlyPersonNamingIdInfo<TId>,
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