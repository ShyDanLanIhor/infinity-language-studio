using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.ProvidedNameIdEntity;

public abstract partial class ProvidedNameIdEntityControllerBase<TContext, TEntity, TId> :
    DbControllerBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
    where TId : notnull
{
    protected ProvidedNameIdEntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}