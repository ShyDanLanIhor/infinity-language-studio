using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamedIdEntity;

public abstract partial class NamedIdEntityControllerBase<TContext, TEntity, TId> :
    DbControllerBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, INamedIdentifiable<TId>
    where TId : notnull
{
    public NamedIdEntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
