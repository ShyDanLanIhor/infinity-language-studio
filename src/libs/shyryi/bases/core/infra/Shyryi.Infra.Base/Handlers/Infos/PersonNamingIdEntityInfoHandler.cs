using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Infos;

public class PersonNamingIdEntityInfoHandler<TContext, TEntity, TDto, TId> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<PersonNamingIdInfo<TId>>, IRunResult<PersonNamingIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<PersonNamingIdInfo<TId>>, IRunResult<PersonNamingIdInfo<TId>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<PersonNamingIdInfo<TId>>, IRunResult<PersonNamingIdInfo<TId>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IPersonNamingIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveById RetrieveByIdRepo { get; }

    public PersonNamingIdEntityInfoHandler(IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveAll retrieveAllRepo,
                                           IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveByIds retrieveByIdsRepo,
                                           IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<PersonNamingIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<PersonNamingIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsPersonNamingIdInfoAllAsync();

    public virtual async Task<IRunResult<PersonNamingIdInfo<TId>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<PersonNamingIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsPersonNamingIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<PersonNamingIdInfo<TId>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<PersonNamingIdInfo<TId>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsPersonNamingIdInfoByIdAsync(query.Id);
}
