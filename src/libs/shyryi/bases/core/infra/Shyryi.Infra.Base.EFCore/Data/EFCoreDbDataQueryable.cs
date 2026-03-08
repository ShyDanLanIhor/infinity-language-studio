using Microsoft.EntityFrameworkCore;
using Shyryi.Shared.Base.IData;
using System.Linq.Expressions;

namespace Shyryi.Infra.Base.EFCore.Data;

internal class EFCoreDbDataQueryable<TEntity> :
    IDbDataQueryable<TEntity>
{
    internal IQueryable<TEntity> Queryable { get; }

    internal EFCoreDbDataQueryable(IQueryable<TEntity> queryable)
    {
        Queryable = queryable;
    }

    public Type ElementType => Queryable.ElementType;

    public Expression Expression => Queryable.Expression;

    public IQueryProvider Provider => Queryable.Provider;

    public IEnumerator<TEntity> GetEnumerator() => Queryable.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public IDbDataQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate)
        => new EFCoreDbDataQueryable<TEntity>(Queryable.Where(predicate));

    public IDbDataQueryable<TResult> Select<TResult>(Expression<Func<TEntity, TResult>> selector)
        => new EFCoreDbDataQueryable<TResult>(Queryable.Select(selector));

    public IOrderedDbDataQueryable<TEntity> OrderBy<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreOrderedDbDataQueryable<TEntity>(Queryable.OrderBy(keySelector));

    public IOrderedDbDataQueryable<TEntity> OrderByDescending<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreOrderedDbDataQueryable<TEntity>(Queryable.OrderByDescending(keySelector));

    public IDbDataQueryable<IGrouping<TKey, TEntity>> GroupBy<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreDbDataQueryable<IGrouping<TKey, TEntity>>(Queryable.GroupBy(keySelector));

    public IDbDataQueryable<TEntity> Skip(int count)
        => new EFCoreDbDataQueryable<TEntity>(Queryable.Skip(count));

    public IDbDataQueryable<TEntity> Take(int count)
        => new EFCoreDbDataQueryable<TEntity>(Queryable.Take(count));

    public IDbDataQueryable<TEntity> Distinct()
        => new EFCoreDbDataQueryable<TEntity>(Queryable.Distinct());

    public IDbDataQueryable<TEntity> DistinctBy<TKey>(Expression<Func<TEntity, TKey>> keySelector)
        => new EFCoreDbDataQueryable<TEntity>(Queryable.DistinctBy(keySelector));

    public Task<Dictionary<TKey, TEntity>> ToDictionaryAsync<TKey>(Func<TEntity, TKey> keySelector, CancellationToken ct = default) where TKey : notnull
        => Queryable.ToDictionaryAsync(keySelector, ct);

    public Task<Dictionary<TKey, TElement>> ToDictionaryAsync<TKey, TElement>(Func<TEntity, TKey> keySelector, Func<TEntity, TElement> elementSelector, CancellationToken ct = default)
        where TKey : notnull
        => Queryable.ToDictionaryAsync(keySelector, elementSelector, ct);

    public Task<List<TEntity>> ToListAsync(CancellationToken ct = default)
        => Queryable.ToListAsync(ct);

    public Task<TEntity[]> ToArrayAsync(CancellationToken ct = default)
        => Queryable.ToArrayAsync(ct);

    public Task<TEntity?> FirstOrDefaultAsync(CancellationToken ct = default)
        => Queryable.FirstOrDefaultAsync(ct);

    public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.FirstOrDefaultAsync(predicate, ct);

    public Task<TEntity> FirstAsync(CancellationToken ct = default)
        => Queryable.FirstAsync(ct);

    public Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.FirstAsync(predicate, ct);

    public Task<TEntity?> LastOrDefaultAsync(CancellationToken ct = default)
        => Queryable.LastOrDefaultAsync(ct);

    public Task<TEntity?> LastOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.LastOrDefaultAsync(predicate, ct);

    public Task<TEntity> LastAsync(CancellationToken ct = default)
        => Queryable.LastAsync(ct);

    public Task<TEntity> LastAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.LastAsync(predicate, ct);

    public Task<TEntity?> SingleOrDefaultAsync(CancellationToken ct = default)
        => Queryable.SingleOrDefaultAsync(ct);

    public Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.SingleOrDefaultAsync(predicate, ct);

    public Task<TEntity> SingleAsync(CancellationToken ct = default)
        => Queryable.SingleAsync(ct);

    public Task<TEntity> SingleAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.SingleAsync(predicate, ct);

    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.AnyAsync(predicate, ct);

    public Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.AllAsync(predicate, ct);

    public async Task<bool> NoneAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => !await Queryable.AnyAsync(predicate, ct);

    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        => Queryable.CountAsync(predicate, ct);

    public Task<TResult> MaxAsync<TResult>(Expression<Func<TEntity, TResult>> selector, CancellationToken ct = default)
        => Queryable.MaxAsync(selector, ct);

    public Task<TResult> MinAsync<TResult>(Expression<Func<TEntity, TResult>> selector, CancellationToken ct = default)
        => Queryable.MinAsync(selector, ct);
}
