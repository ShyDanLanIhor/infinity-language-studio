using System.Linq.Expressions;

namespace Shyryi.Shared.Base.IData;

public interface IDbDataQueryable<TEntity> :
    IQueryable<TEntity>
{
    IDbDataQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate);

    IDbDataQueryable<TResult> Select<TResult>(Expression<Func<TEntity, TResult>> selector);

    IOrderedDbDataQueryable<TEntity> OrderBy<TKey>(Expression<Func<TEntity, TKey>> keySelector);

    IOrderedDbDataQueryable<TEntity> OrderByDescending<TKey>(Expression<Func<TEntity, TKey>> keySelector);

    IDbDataQueryable<IGrouping<TKey, TEntity>> GroupBy<TKey>(Expression<Func<TEntity, TKey>> keySelector);

    IDbDataQueryable<TEntity> Skip(int count);

    IDbDataQueryable<TEntity> Take(int count);

    IDbDataQueryable<TEntity> Distinct();

    IDbDataQueryable<TEntity> DistinctBy<TKey>(Expression<Func<TEntity, TKey>> keySelector);

    Task<Dictionary<TKey, TEntity>> ToDictionaryAsync<TKey>(Func<TEntity, TKey> keySelector, CancellationToken ct = default) where TKey : notnull;

    Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey, TElement>(Func<TEntity, TKey> keySelector, Func<TEntity, TElement> elementSelector, CancellationToken ct = default) where TKey : notnull;

    Task<List<TEntity>> ToListAsync(CancellationToken ct = default);

    Task<TEntity[]> ToArrayAsync(CancellationToken ct = default);

    Task<TEntity?> FirstOrDefaultAsync(CancellationToken ct = default);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TEntity> FirstAsync(CancellationToken ct = default);

    Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TEntity?> LastOrDefaultAsync(CancellationToken ct = default);

    Task<TEntity?> LastOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TEntity> LastAsync(CancellationToken ct = default);

    Task<TEntity> LastAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TEntity?> SingleOrDefaultAsync(CancellationToken ct = default);

    Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TEntity> SingleAsync(CancellationToken ct = default);

    Task<TEntity> SingleAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<bool> NoneAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

    Task<TResult> MaxAsync<TResult>(Expression<Func<TEntity, TResult>> selector, CancellationToken ct = default);

    Task<TResult> MinAsync<TResult>(Expression<Func<TEntity, TResult>> selector, CancellationToken ct = default);
}
