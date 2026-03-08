using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface Retrieving :
        IEntityRepo<TContext>
    {
        public interface RetrieveAll<TEntity> :
            Retrieving
            where TEntity : class, IDbEntity
        {
            public async Task<IRunResult<TEntity[]>> RetrieveAllAsync()
            {
                var entities = await QueryEntities<TEntity>().ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveWhere<TEntity> :
            Retrieving
            where TEntity : class, IDbEntity
        {
            public async Task<IRunResult<TEntity[]>> RetrieveWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate).ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveAllAsIds<TEntity, TId> :
            Retrieving
            where TEntity : class, IDbEntity, IIdentifiable<TId>
            where TId : notnull
        {
            public async Task<IRunResult<TId[]>> RetrieveAllAsIdsAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(entity => entity.Id).ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveByIds<TEntity, TId> :
            Retrieving
            where TEntity : class, IDbEntity, IIdentifiable<TId>
            where TId : notnull
        {
            public async Task<IRunResult<TEntity[]>> RetrieveByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id)).ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveById<TEntity, TId> :
            Retrieving
            where TEntity : class, IDbEntity, IIdentifiable<TId>
            where TId : notnull
        {
            public async Task<IRunResult<TEntity?>> RetrieveByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().FirstOrDefaultAsync(e => e.Id.Equals(id));

                if (entity is null)
                {
                    return NotFoundOutres.WithMessage<TEntity?>($"Entity of type {typeof(TEntity).Name} was not found by id = {id?.ToString()}");
                }

                var result = SuccessOutres.WithValue(entity);

                return result!;
            }
        }
    }
}
