using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.App.Base.IRepos;

public interface IRepoBase<TContext>
    where TContext : IDbDataContext
{
    protected TContext DbDataContext { get; }

    protected IDbDataQueryable<TEntity> QueryEntities<TEntity>()
        where TEntity : class, IDbEntity;

    protected IDbDataQueryable<TEntity> QueryEntity<TEntity>()
        where TEntity : class, IDbEntity;
}
