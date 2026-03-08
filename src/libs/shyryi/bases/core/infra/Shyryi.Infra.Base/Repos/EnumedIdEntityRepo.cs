using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Numerics;

namespace Shyryi.Infra.Base.Repos;

public class EnumedIdEntityRepo<TContext, TEntity, TId, TEnum> :
    RepoBase<TContext>,
    IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
    IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
    IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
    IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
    IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
    IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
    IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
    IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
    IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
    IEntityRepo<TContext>.Creating<TEntity>.Create,
    IEntityRepo<TContext>.Updating<TEntity>.Update,
    IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate,
    IEntityRepo<TContext>.Deleting.Delete<TEntity>,
    IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public EnumedIdEntityRepo(TContext dbDataContext) :
        base(dbDataContext)
    {
    }
}
