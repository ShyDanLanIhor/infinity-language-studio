using Shyryi.Infra.Base.EFCore.Data;
using Shyryi.Shared.Base.IData;

namespace Shyryi.Infra.Base.EFCore.Utils;

internal static class EFCoreDbDataQueryableUtil
{
    internal static IDbDataQueryable<TEntity> ToDbDataQueryable<TEntity>(this IQueryable<TEntity> source)
    {
        return new EFCoreDbDataQueryable<TEntity>(source);
    }
}
