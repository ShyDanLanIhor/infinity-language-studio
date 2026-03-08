using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;
using System.Numerics;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface ForEnumedIdInfo<TEntity, TId, TEnum> :
        IEntityRepo<TContext>
        where TEntity : class, IDbEntity, IEnumedIdentifiable<TId, TEnum>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
        public interface RetrieveAll :
            ForEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> RetrieveAsEnumedIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new EnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveWhere :
            ForEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> RetrieveAsEnumedIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new EnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveByIds :
            ForEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> RetrieveAsEnumedIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new EnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveById :
            ForEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<EnumedIdInfo<TId, TEnum>?>> RetrieveAsEnumedIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().FirstOrDefaultAsync(e => e.Id.Equals(id));

                if (entity is null)
                {
                    return NotFoundOutres.Empty<EnumedIdInfo<TId, TEnum>?>();
                }

                var named = new EnumedIdInfo<TId, TEnum>
                {
                    Id = entity.Id,
                };

                var result = SuccessOutres.WithValue(named);

                return result!;
            }
        }
    }
}
