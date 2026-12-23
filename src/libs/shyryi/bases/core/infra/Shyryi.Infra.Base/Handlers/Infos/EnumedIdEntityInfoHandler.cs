using Shyryi.App.Base.IRepos;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Numerics;

namespace Shyryi.Infra.Base.Handlers.Infos;

public class EnumedIdEntityInfoHandler<TContext, TEntity, TDto, TId, TEnum> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<EnumedIdInfo<TId, TEnum>>, IRunResult<EnumedIdInfo<TId, TEnum>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<EnumedIdInfo<TId, TEnum>>, IRunResult<EnumedIdInfo<TId, TEnum>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<EnumedIdInfo<TId, TEnum>>, IRunResult<EnumedIdInfo<TId, TEnum>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IEnumedIdentifiable<TId, TEnum>
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    protected IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById RetrieveByIdRepo { get; }

    public EnumedIdEntityInfoHandler(IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll retrieveAllRepo,
                                     IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds retrieveByIdsRepo,
                                     IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<EnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsEnumedIdInfoAllAsync();

    public virtual async Task<IRunResult<EnumedIdInfo<TId, TEnum>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<EnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsEnumedIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<EnumedIdInfo<TId, TEnum>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<EnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsEnumedIdInfoByIdAsync(query.Id);
}
