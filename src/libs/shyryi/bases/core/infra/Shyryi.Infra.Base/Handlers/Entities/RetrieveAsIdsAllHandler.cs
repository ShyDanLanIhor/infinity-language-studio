using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class RetrieveAsIdsAllHandler<TContext, TEntity, TDto, TId> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveAsIdsAll, IRunResult<TId[]>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId> Repo { get; }

    public RetrieveAsIdsAllHandler(IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId> repo)
    {
        Repo = repo;
    }

    public virtual async Task<IRunResult<TId[]>> Handle(EntityQuery<TDto, TId>.RetrieveAsIdsAll query, CancellationToken cancellationToken)
        => await Repo.RetrieveAllAsIdsAsync();
}
