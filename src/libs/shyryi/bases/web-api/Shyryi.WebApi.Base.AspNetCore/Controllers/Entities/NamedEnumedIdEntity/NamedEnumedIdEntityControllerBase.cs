using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.Entity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using System.Numerics;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamedEnumedIdEntity;

public abstract partial class NamedEnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum> :
    EntityControllerBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public NamedEnumedIdEntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
