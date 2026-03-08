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
    public interface ForNamedEnumedIdInfo<TEntity, TId, TEnum> :
        IEntityRepo<TContext>
        where TEntity : class, IDbEntity, INamedEnumedIdentifiable<TId, TEnum>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
        public interface RetrieveAll :
            ForNamedEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsNamedEnumedIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new NamedEnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveWhere :
            ForNamedEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsNamedEnumedIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new NamedEnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveByIds :
            ForNamedEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsNamedEnumedIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new NamedEnumedIdInfo<TId, TEnum>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveById :
            ForNamedEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> RetrieveAsNamedEnumedIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id.Equals(id))
                                                         .Select(e => new NamedEnumedIdInfo<TId, TEnum>
                                                         {
                                                             Id = e.Id,
                                                             Name = e.Name,
                                                         })
                                                         .FirstOrDefaultAsync(e => e.Id.Equals(id));

                if (entity is null) return NotFoundOutres.Empty<NamedEnumedIdInfo<TId, TEnum>?>();

                var result = SuccessOutres.WithValue(entity);
                return result!;
            }
        }
    }
}
