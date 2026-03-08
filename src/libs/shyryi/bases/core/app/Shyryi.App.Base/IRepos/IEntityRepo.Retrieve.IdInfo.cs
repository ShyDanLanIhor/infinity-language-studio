using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface ForIdInfo<TEntity, TId> :
        IEntityRepo<TContext>
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TId : notnull
    {
        public interface RetrieveAll :
            ForIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<IdInfo<TId>[]>> RetrieveAsIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new IdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveWhere :
            ForIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<IdInfo<TId>[]>> RetrieveAsIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new IdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveByIds :
            ForIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<IdInfo<TId>[]>> RetrieveAsIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new IdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveById :
            ForIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<IdInfo<TId>?>> RetrieveAsIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id.Equals(id))
                                                         .Select(e => new IdInfo<TId>
                                                         {
                                                             Id = e.Id,
                                                         })
                                                         .FirstOrDefaultAsync();

                if (entity is null) return NotFoundOutres.Empty<IdInfo<TId>?>();

                var result = SuccessOutres.WithValue(entity);
                return result!;
            }
        }
    }
}
