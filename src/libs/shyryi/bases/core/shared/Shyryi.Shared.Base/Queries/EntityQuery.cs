using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;

namespace Shyryi.Shared.Base.Queries;

// The DTO is the resource key: one DTO type maps to exactly one entity on the server side.
public static class EntityQuery<TDto, TId>
    where TDto : class
    where TId : notnull
{
    public sealed record RetrieveAll :
        IQuery<IRunResult<TDto[]>>;

    public sealed record RetrieveAsIdsAll :
        IQuery<IRunResult<TId[]>>;

    public sealed record RetrieveByIds(IEnumerable<TId> Ids) :
        IQuery<IRunResult<TDto[]>>;

    public sealed record RetrieveById(TId Id) :
        IQuery<IRunResult<TDto?>>;

    // TInfo is the projection (IdInfo<TId>, NamedIdInfo<TId>, ...); the entity registration decides how it is built.
    public sealed record RetrieveInfoAll<TInfo> :
        IQuery<IRunResult<TInfo[]>>
        where TInfo : class;

    public sealed record RetrieveInfoByIds<TInfo>(IEnumerable<TId> Ids) :
        IQuery<IRunResult<TInfo[]>>
        where TInfo : class;

    public sealed record RetrieveInfoById<TInfo>(TId Id) :
        IQuery<IRunResult<TInfo?>>
        where TInfo : class;
}
