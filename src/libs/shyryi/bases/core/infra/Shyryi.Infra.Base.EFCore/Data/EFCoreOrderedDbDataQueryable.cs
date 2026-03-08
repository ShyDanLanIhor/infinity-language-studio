using Shyryi.Shared.Base.IData;
using System.Linq.Expressions;

namespace Shyryi.Infra.Base.EFCore.Data;

internal class EFCoreOrderedDbDataQueryable<TEntity> :
    EFCoreDbDataQueryable<TEntity>,
    IOrderedDbDataQueryable<TEntity>
{
    internal EFCoreOrderedDbDataQueryable(IOrderedQueryable<TEntity> queryable) :
        base(queryable)
    {
    }

    public IOrderedDbDataQueryable<TEntity> ThenBy<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreOrderedDbDataQueryable<TEntity>(((IOrderedQueryable<TEntity>)Queryable).ThenBy(keySelector));

    public IOrderedDbDataQueryable<TEntity> ThenByDescending<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreOrderedDbDataQueryable<TEntity>(((IOrderedQueryable<TEntity>)Queryable).ThenByDescending(keySelector));
}
