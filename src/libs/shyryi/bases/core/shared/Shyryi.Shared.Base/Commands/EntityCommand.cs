using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Extras.Patching.Impl;

namespace Shyryi.Shared.Base.Commands;

public static class EntityCommand<TDto, TId>
    where TDto : class
    where TId : notnull
{
    public sealed record Create(TDto Data) :
        ICommand<IRunOutcome>;

    public sealed record Update(TDto Data) :
        IIdempotentCommand<IRunOutcome>;

    public sealed record CreateOrUpdate(TDto Data) :
        IIdempotentCommand<IRunOutcome>;

    public sealed record DeleteById(TId Id) :
        IIdempotentCommand<IRunOutcome>;

    // Changes only the properties the patch carries (e.g. those edited in a draft); the others keep their stored values.
    public sealed record Patch(TId Id, ObjectPatch<TDto> Data) :
        IPatchCommand<IRunOutcome>;
}
