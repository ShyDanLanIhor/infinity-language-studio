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

public class ProvidedNameEnumedIdEntityInfoHandler<TContext, TEntity, TDto, TId, TEnum> :
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoAll<NamedEnumedIdInfo<TId, TEnum>>, IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedEnumedIdInfo<TId, TEnum>>, IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>,
    IQueryHandler<EntityQuery<TDto, TId>.RetrieveInfoById<NamedEnumedIdInfo<TId, TEnum>>, IRunResult<NamedEnumedIdInfo<TId, TEnum>?>>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IProvidedNameEnumedIdentifiable<TId, TEnum>
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    protected IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll RetrieveAllRepo { get; }
    protected IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds RetrieveByIdsRepo { get; }
    protected IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById RetrieveByIdRepo { get; }

    public ProvidedNameEnumedIdEntityInfoHandler(IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll retrieveAllRepo,
                                                 IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds retrieveByIdsRepo,
                                                 IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById retrieveByIdRepo)
    {
        RetrieveAllRepo = retrieveAllRepo;
        RetrieveByIdsRepo = retrieveByIdsRepo;
        RetrieveByIdRepo = retrieveByIdRepo;
    }

    public virtual async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoAll<NamedEnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveAllRepo.RetrieveAsProvidedNameEnumedIdInfoAllAsync();

    public virtual async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> Handle(EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedEnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveByIdsRepo.RetrieveAsProvidedNameEnumedIdInfoByIdsAsync(query.Ids);

    public virtual async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> Handle(EntityQuery<TDto, TId>.RetrieveInfoById<NamedEnumedIdInfo<TId, TEnum>> query, CancellationToken cancellationToken)
        => await RetrieveByIdRepo.RetrieveAsProvidedNameEnumedIdInfoByIdAsync(query.Id);
}
