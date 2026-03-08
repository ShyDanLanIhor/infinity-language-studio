using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;

public abstract partial class NamableIdEntityControllerBase<TContext, TEntity, TId> :
    DbControllerBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, INamableIdentifiable<TId>
    where TId : notnull
{
    protected NamableIdEntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}