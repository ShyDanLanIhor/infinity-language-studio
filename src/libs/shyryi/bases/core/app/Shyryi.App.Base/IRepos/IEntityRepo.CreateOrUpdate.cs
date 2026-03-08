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
    public interface CreatingOrUpdating<TEntity> :
        IEntityRepo<TContext>
        where TEntity : class, IDbEntity
    {
        public interface CreateOrUpdate :
            CreatingOrUpdating<TEntity>
        {
            public async Task<IRunOutcome> CreateOrUpdateAsync(TEntity entity)
            {
                var containsResult = await DbDataContext.ContainsDbEntityAsync<TEntity>(entity);

                switch (containsResult)
                {
                    case SuccessOutres:
                        {
                            var creatingResult = await DbDataContext.AddDbEntityAsync<TEntity>(entity);
                            if (creatingResult.IsFailed()) return creatingResult;

                            var result = SuccessOutres.Empty();

                            return result;
                        }
                    case NotFoundOutres:
                        {
                            var updatingResult = await DbDataContext.UpdateDbEntityAsync<TEntity>(entity);
                            if (updatingResult.IsFailed()) return updatingResult;

                            var result = SuccessOutres.Empty();

                            return result;
                        }
                    default:
                        return containsResult;
                }
            }
        }
    }
}
