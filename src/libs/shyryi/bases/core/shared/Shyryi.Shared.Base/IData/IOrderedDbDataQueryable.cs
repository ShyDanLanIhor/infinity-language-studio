using System.Linq.Expressions;

namespace Shyryi.Shared.Base.IData;

public interface IOrderedDbDataQueryable<TEntity> :
    IDbDataQueryable<TEntity>
{
    IOrderedDbDataQueryable<TEntity> ThenBy<TKey>(Expression<Func<TEntity, TKey>> keySelector);

    IOrderedDbDataQueryable<TEntity> ThenByDescending<TKey>(Expression<Func<TEntity, TKey>> keySelector);
}
