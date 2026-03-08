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

public interface IProvidedNameIdEntityServiceProxy<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface ReadonlyIdInfo<TRepo, TEntity, TId> :
        IIdEntityServiceProxy<TContext>,
        IProvidedNameIdEntityService<TContext>.ReadonlyIdInfo<TId>
        where TRepo : IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById
        where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
        where TId : notnull
    {
        public TRepo Repo { get; }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        async Task<IRunResult<NamedIdInfo<TId>[]>> IProvidedNameIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsProvidedNameIdInfoAll()
            => await Repo.RetrieveAsProvidedNameIdInfoAllAsync();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamedIdInfo<TId>[]>> IProvidedNameIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsProvidedNameIdInfoByIds(IdsRequest<TId> request)
            => await Repo.RetrieveAsProvidedNameIdInfoByIdsAsync(request.Ids);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<NamedIdInfo<TId>?>> IProvidedNameIdEntityService<TContext>.ReadonlyIdInfo<TId>.RetrieveAsProvidedNameIdInfoById(IdRequest<TId> request)
            => await Repo.RetrieveAsProvidedNameIdInfoByIdAsync(request.Id);
    }

    public interface Readonly<TRepo, TEntity, TDto, TId> :
        ReadonlyIdInfo<TRepo, TEntity, TId>,
        IEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId>,
        IProvidedNameIdEntityService<TContext>.Readonly<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface AppendOnly<TRepo, TEntity, TDto, TId> :
        Readonly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>,
        IProvidedNameIdEntityService<TContext>.AppendOnly<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {

    }

    public interface Crud<TRepo, TEntity, TDto, TId> :
        AppendOnly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId>,
        IProvidedNameIdEntityService<TContext>.Crud<TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById,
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
        where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {

    }
}