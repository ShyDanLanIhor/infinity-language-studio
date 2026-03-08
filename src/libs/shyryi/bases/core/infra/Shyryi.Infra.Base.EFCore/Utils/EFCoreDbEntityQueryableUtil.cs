using Shyryi.Infra.Base.EFCore.Data;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Utils;

internal static class EFCoreDbEntityQueryableUtil
{
    internal static IDbEntityQueryable<TEntity> ToDbEntityQueryable<TEntity>(this IQueryable<TEntity> source)
        where TEntity : class, IDbEntity
    {
        return new EFCoreDbEntityQueryable<TEntity>(source);
    }
}
