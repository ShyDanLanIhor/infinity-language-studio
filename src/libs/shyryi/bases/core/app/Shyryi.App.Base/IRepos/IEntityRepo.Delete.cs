using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Utils;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface Deleting :
        IRepoBase<TContext>
    {
        public interface Delete<TEntity> :
            Deleting
            where TEntity : class, IDbEntity
        {
            public async Task<IRunOutcome> DeleteAsync(TEntity entity)
            {
                var removingResult = await DbDataContext.RemoveDbEntityAsync<TEntity>(entity);
                if (removingResult.IsFailed()) return removingResult;

                await DbDataContext.SaveChangesAsync();

                var result = SuccessOutres.Empty();

                return result;
            }
        }

        public interface DeleteById<TEntity, TId> :
            Deleting
            where TEntity : class, IDbEntity, IIdentifiable<TId>
            where TId : notnull
        {
            public async Task<IRunOutcome> DeleteByIdAsync(TId id)
            {
                var entity = await DbDataContext.DbEntity<TEntity>().FirstOrDefaultAsync(e => e.Id.Equals(id));
                if (entity is null) return NotFoundOutres.WithMessage($"Entity with id '{id}' not found.");

                var removingResult = await DbDataContext.RemoveDbEntityAsync<TEntity>(entity);
                if (removingResult.IsFailed()) return removingResult;

                await DbDataContext.SaveChangesAsync();

                var result = SuccessOutres.Empty();

                return result;
            }
        }
    }
}
