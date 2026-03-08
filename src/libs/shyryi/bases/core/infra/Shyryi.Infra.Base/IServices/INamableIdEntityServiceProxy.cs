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

namespace Shyryi.Infra.Base.IServices;

public interface INamableIdEntityServiceProxy<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyIdInfo<TRepo, TEntity, TId> :
        IIdEntityServiceProxy<TContext>,
        INamableIdEntityService<TContext>.ReadonlyIdInfo<TId>
        where TRepo : IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById
        where TEntity : class, IDbEntity, INamableIdentifiable<TId>
        where TId : notnull
    {
        public TRepo Repo { get; }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        async Task<IRunResult<NamableIdInfo<TId>[]>> INamableIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsNamableIdInfoAll()
            => await Repo.RetrieveAsNamableIdInfoAllAsync();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamableIdInfo<TId>[]>> INamableIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsNamableIdInfoByIds(IdsRequest<TId> request)
            => await Repo.RetrieveAsNamableIdInfoByIdsAsync(request.Ids);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamableIdInfo<TId>?>> INamableIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsNamableIdInfoById(IdRequest<TId> request)
            => await Repo.RetrieveAsNamableIdInfoByIdAsync(request.Id);
    }

    public interface Readonly<TRepo, TEntity, TDto, TId> :
        ReadonlyIdInfo<TRepo, TEntity, TId>,
        IEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId>,
        INamableIdEntityService<TContext>.Readonly<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TEntity : class, IDbEntity, INamableIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface AppendOnly<TRepo, TEntity, TDto, TId> :
        Readonly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>,
        INamableIdEntityService<TContext>.AppendOnly<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TEntity : class, IDbEntity, INamableIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface Crud<TRepo, TEntity, TDto, TId> :
        AppendOnly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId>,
        INamableIdEntityService<TContext>.Crud<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById,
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
        where TEntity : class, IDbEntity, INamableIdentifiable<TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {

    }
}