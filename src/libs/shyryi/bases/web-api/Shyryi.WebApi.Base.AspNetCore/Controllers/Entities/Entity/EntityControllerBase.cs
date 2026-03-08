using Shyryi.Shared.Base.IData;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.Entity;

public abstract partial class EntityControllerBase<TContext> :
    DbControllerBase<TContext>
    where TContext : IDbDataContext
{
    public EntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
