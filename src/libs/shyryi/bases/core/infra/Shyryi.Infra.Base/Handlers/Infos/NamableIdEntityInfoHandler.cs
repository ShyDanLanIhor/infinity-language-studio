using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Infos;

public class NamableIdEntityInfoHandler<TContext, TEntity, TDto, TId> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<NamableIdInfo<TId>>, IRunResult<NamableIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<NamableIdInfo<TId>>, IRunResult<NamableIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<NamableIdInfo<TId>>, IRunResult<NamableIdInfo<TId>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, INamableIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById RetrieveByIdRepo { get; }

    public NamableIdEntityInfoHandler(IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll retrieveAllRepo,
                                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds retrieveByIdsRepo,
                                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<NamableIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<NamableIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsNamableIdInfoAllAsync();

    public virtual async Task<IRunResult<NamableIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamableIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsNamableIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<NamableIdInfo<TId>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<NamableIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsNamableIdInfoByIdAsync(query.Id);
}
