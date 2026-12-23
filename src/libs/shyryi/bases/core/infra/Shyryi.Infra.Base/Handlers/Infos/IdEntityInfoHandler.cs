using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Infos;

public class IdEntityInfoHandler<TContext, TEntity, TDto, TId> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<IdInfo<TId>>, IRunResult<IdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<IdInfo<TId>>, IRunResult<IdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<IdInfo<TId>>, IRunResult<IdInfo<TId>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveById RetrieveByIdRepo { get; }

    public IdEntityInfoHandler(IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveAll retrieveAllRepo,
                               IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveByIds retrieveByIdsRepo,
                               IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<IdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<IdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsIdInfoAllAsync();

    public virtual async Task<IRunResult<IdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<IdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<IdInfo<TId>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<IdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsIdInfoByIdAsync(query.Id);
}
