using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.Entity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using System.Numerics;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.EnumedIdEntity;

public abstract partial class EnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum> :
    EntityControllerBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public EnumedIdEntityControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
