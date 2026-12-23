using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Infos;

public class ProvidedNameIdEntityInfoHandler<TContext, TEntity, TDto, TId> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<NamedIdInfo<TId>>, IRunResult<NamedIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedIdInfo<TId>>, IRunResult<NamedIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<NamedIdInfo<TId>>, IRunResult<NamedIdInfo<TId>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById RetrieveByIdRepo { get; }

    public ProvidedNameIdEntityInfoHandler(IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveAll retrieveAllRepo,
                                           IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveByIds retrieveByIdsRepo,
                                           IEntityRepo<TContext>.ForProvidedNameIdInfo<TEntity, TId>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<NamedIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<NamedIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsProvidedNameIdInfoAllAsync();

    public virtual async Task<IRunResult<NamedIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsProvidedNameIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<NamedIdInfo<TId>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<NamedIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsProvidedNameIdInfoByIdAsync(query.Id);
}
