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

public class RetrieveAllHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveAll, IRunResult<TDto[]>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity> Repo { get; }

    public RetrieveAllHandler(IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity> repo,
                              TContext dbDataContext,
                              IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        Repo = repo;
    }

    public virtual async Task<IRunResult<TDto[]>> Handle(EntityQuery<TDto, TId>.RetrieveAll query, CancellationToken cancellationToken)
    {
        var entitiesResult = await Repo.RetrieveAllAsync();

        if (entitiesResult.IsFailed()) return entitiesResult.MapRunResult(Array.Empty<TDto>());

        var dtos = await ToDtosAsync(entitiesResult.Value);

        var result = SuccessOutres.WithValue(dtos);

        return result!;
    }
}
