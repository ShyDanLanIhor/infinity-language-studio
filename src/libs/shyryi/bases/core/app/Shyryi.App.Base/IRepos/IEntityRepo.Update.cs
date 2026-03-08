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
    public interface Updating<TEntity> :
        IEntityRepo<TContext>
        where TEntity : class, IDbEntity
    {
        public interface Update :
            Updating<TEntity>
        {
            public async Task<IRunOutcome> UpdateAsync(TEntity entity)
            {
                var updatingResult = await DbDataContext.UpdateDbEntityAsync<TEntity>(entity);
                if (updatingResult.IsFailed()) return updatingResult;

                await DbDataContext.SaveChangesAsync();

                var result = SuccessOutres.Empty();

                return result;
            }
        }
    }
}
