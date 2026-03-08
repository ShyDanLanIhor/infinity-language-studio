using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Repos;

public class ProvidedNameIdEntityRepo<TContext, TEntity, TId> :
    RepoBase<TContext>,
    IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll,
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
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
    where TId : notnull
{
    public ProvidedNameIdEntityRepo(TContext dbDataContext) :
        base(dbDataContext)
    {
    }
}