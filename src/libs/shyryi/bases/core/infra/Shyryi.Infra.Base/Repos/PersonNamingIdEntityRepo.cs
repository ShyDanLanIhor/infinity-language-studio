using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Repos;

public class PersonNamingIdEntityRepo<TContext, TEntity, TId> :
    RepoBase<TContext>,
    IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveAll,
    IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveWhere,
    IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveByIds,
    IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveById,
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
    where TEntity : class, IDbEntity, IPersonNamingIdentifiable<TId>
    where TId : notnull
{
    public PersonNamingIdEntityRepo(TContext dbDataContext) :
        base(dbDataContext)
    {
    }
}