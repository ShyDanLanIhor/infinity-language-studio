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

public class RetrieveByIdHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveById, IRunResult<TDto?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> Repo { get; }

    public RetrieveByIdHandler(IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> repo,
                               TContext dbDataContext,
                               IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        Repo = repo;
    }

    public virtual async Task<IRunResult<TDto?>> Handle(EntityQuery<TDto, TId>.RetrieveById query, CancellationToken cancellationToken)
    {
        var entityResult = await Repo.RetrieveByIdAsync(query.Id);

        if (entityResult.IsFailed()) return entityResult.MapRunResult((TDto?)null);

        var dto = await InjectionService.ToDtoAsync(entityResult.Value!, GetDefaultInjectionRequest());

        var result = SuccessOutres.WithValue(dto);

        return result!;
    }
}
