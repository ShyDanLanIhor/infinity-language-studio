using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;

namespace Shyryi.Shared.Base.IData;

public interface IDbEntityQueryable<TEntity> :
    IDbDataQueryable<TEntity>
    where TEntity : class, IDbEntity
{
    IDbEntityQueryable<TEntity> Include<TProperty>(Expression<Func<TEntity, TProperty>> navigationPropertyPath);

    IDbEntityQueryable<TEntity> IncludeMany<TProperty>(Expression<Func<TEntity, IEnumerable<TProperty>>> navigationPropertyPath);

    IDbEntityQueryable<TEntity> ThenInclude<TPreviousProperty, TProperty>(Expression<Func<TPreviousProperty, TProperty>> navigationPropertyPath);

    IDbEntityQueryable<TEntity> ThenIncludeMany<TPreviousProperty, TProperty>(Expression<Func<TPreviousProperty, IEnumerable<TProperty>>> navigationPropertyPath);
}

public static class DbEntityQueryableUtil
{
    public static IDbDataQueryable<TEntity> AsDbDataQueryable<TEntity>(this IDbEntityQueryable<TEntity> source)
        where TEntity : class, IDbEntity
        => source;
    public static IDbDataQueryable<TEntity> AsDbDataQueryable<TEntity>(this IOrderedDbDataQueryable<TEntity> source)
        where TEntity : class, IDbEntity
        => source;
}