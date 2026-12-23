using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Mappers;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class RetrieveByIdsHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveByIds, IRunResult<TDto[]>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId> Repo { get; }

    public RetrieveByIdsHandler(IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId> repo,
                                TContext dbDataContext,
                                IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        Repo = repo;
    }

    public virtual async Task<IRunResult<TDto[]>> Handle(EntityQuery<TDto, TId>.RetrieveByIds query, CancellationToken cancellationToken)
    {
        var entitiesResult = await Repo.RetrieveByIdsAsync(query.Ids);

        if (entitiesResult.IsFailed()) return entitiesResult.MapRunResult(Array.Empty<TDto>());

        var dtos = await ToDtosAsync(entitiesResult.Value);

        var result = SuccessOutres.WithValue(dtos);

        return result!;
    }
}
