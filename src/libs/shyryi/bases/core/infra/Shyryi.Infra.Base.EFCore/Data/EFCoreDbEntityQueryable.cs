using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;

namespace Shyryi.Infra.Base.EFCore.Data;

internal class EFCoreDbEntityQueryable<TEntity> :
    EFCoreDbDataQueryable<TEntity>,
    IDbEntityQueryable<TEntity>
    where TEntity : class, IDbEntity
{
    internal EFCoreDbEntityQueryable(IQueryable<TEntity> queryable) :
        base(queryable)
    {
    }

    public IDbEntityQueryable<TEntity> Include<TProperty>(Expression<Func<TEntity, TProperty>> navigationPropertyPath)
    {
        var included = Queryable.Include(navigationPropertyPath);
        return new EFCoreDbEntityQueryable<TEntity>(included);
    }

    public IDbEntityQueryable<TEntity> IncludeMany<TProperty>(Expression<Func<TEntity, IEnumerable<TProperty>>> navigationPropertyPath)
    {
        var included = Queryable.Include(navigationPropertyPath);
        return new EFCoreDbEntityQueryable<TEntity>(included);
    }

    public IDbEntityQueryable<TEntity> ThenInclude<TPreviousProperty, TProperty>(Expression<Func<TPreviousProperty, TProperty>> navigationPropertyPath)
    {
        // Note: ThenInclude works only after Include or ThenInclude, so to implement it correctly,
        // you typically need to store the Include chain state.
        // For simplicity here, we just cast to IQueryable and apply ThenInclude assuming caller uses it properly.
        // In real implementation, consider wrapping IncludeChain objects.
        var queryWithThenInclude = Queryable as IIncludableQueryable<TEntity, TPreviousProperty>;
        if (queryWithThenInclude == null)
            throw new InvalidOperationException("ThenInclude can be called only after Include or ThenInclude.");

        var included = queryWithThenInclude.ThenInclude(navigationPropertyPath);
        return new EFCoreDbEntityQueryable<TEntity>(included);
    }

    public IDbEntityQueryable<TEntity> ThenIncludeMany<TPreviousProperty, TProperty>(Expression<Func<TPreviousProperty, IEnumerable<TProperty>>> navigationPropertyPath)
    {
        var queryWithThenInclude = Queryable as IIncludableQueryable<TEntity, TPreviousProperty>;
        if (queryWithThenInclude == null)
            throw new InvalidOperationException("ThenIncludeMany can be called only after Include or ThenInclude.");

        var included = queryWithThenInclude.ThenInclude(navigationPropertyPath);
        return new EFCoreDbEntityQueryable<TEntity>(included);
    }
}
