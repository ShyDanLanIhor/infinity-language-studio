using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Numerics;

namespace Shyryi.Infra.Base.IServices;

public interface INamedEnumedIdEntityServiceProxy<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyEnumedIdInfo<TRepo, TEntity, TId, TEnum> :
        IEnumedIdEntityServiceProxy<TContext>,
        INamedEnumedIdEntityService<TContext>.ReadonlyEnumedIdInfo<TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById
        where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
        public TRepo Repo { get; }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> INamedEnumedIdEntityService<TContext>.ReadonlyEnumedIdInfo<TId, TEnum>.RetrieveAsNamedEnumedIdInfoAll()
            => await Repo.RetrieveAsNamedEnumedIdInfoAllAsync();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> INamedEnumedIdEntityService<TContext>.ReadonlyEnumedIdInfo<TId, TEnum>.RetrieveAsNamedEnumedIdInfoByIds(IdsRequest<TId> request)
            => await Repo.RetrieveAsNamedEnumedIdInfoByIdsAsync(request.Ids);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> INamedEnumedIdEntityService<TContext>.ReadonlyEnumedIdInfo<TId, TEnum>.RetrieveAsNamedEnumedIdInfoById(IdRequest<TId> request)
            => await Repo.RetrieveAsNamedEnumedIdInfoByIdAsync(request.Id);
    }

    public interface Readonly<TRepo, TEntity, TDto, TId, TEnum> :
        ReadonlyEnumedIdInfo<TRepo, TEntity, TId, TEnum>,
        IEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId>,
        INamedEnumedIdEntityService<TContext>.Readonly<TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
        where TDto : class
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {

    }

    public interface AppendOnly<TRepo, TEntity, TDto, TId, TEnum> :
        Readonly<TRepo, TEntity, TDto, TId, TEnum>,
        IEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>,
        INamedEnumedIdEntityService<TContext>.AppendOnly<TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
        where TDto : class
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {

    }

    public interface Crud<TRepo, TEntity, TDto, TId, TEnum> :
        AppendOnly<TRepo, TEntity, TDto, TId, TEnum>,
        IEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId>,
        INamedEnumedIdEntityService<TContext>.Crud<TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create,
                      IEntityRepo<TContext>.Updating<TEntity>.Update,
                      IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate,
                      IEntityRepo<TContext>.Deleting.Delete<TEntity>,
                      IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId>
        where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
        where TDto : class, IIdentifiable<TId>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {

    }
}
