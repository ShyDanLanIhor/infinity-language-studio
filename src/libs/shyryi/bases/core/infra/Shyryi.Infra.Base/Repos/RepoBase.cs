using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Repos;

public abstract class RepoBase<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    protected TContext DbDataContext { get; set; }

    TContext IRepoBase<TContext>.DbDataContext
    {
        get => DbDataContext;
    }

    public RepoBase(TContext dbDataContext)
    {
        DbDataContext = dbDataContext;
    }

    public virtual IDbDataQueryable<TEntity> QueryEntities<TEntity>()
        where TEntity : class, IDbEntity
        => DbDataContext.DbEntity<TEntity>();

    public virtual IDbDataQueryable<TEntity> QueryEntity<TEntity>()
        where TEntity : class, IDbEntity
        => DbDataContext.DbEntity<TEntity>();
}
