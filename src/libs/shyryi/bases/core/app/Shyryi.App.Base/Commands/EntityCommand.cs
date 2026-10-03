using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;

namespace Shyryi.App.Base.Commands;

public static class EntityCommand<TDto, TId>
    where TDto : class
    where TId : notnull
{
    public sealed record Create(TDto Data) :
        ICommand<IRunOutcome>;

    public sealed record Update(TDto Data) :
        ICommand<IRunOutcome>;

    public sealed record CreateOrUpdate(TDto Data) :
        ICommand<IRunOutcome>;

    public sealed record Delete(TDto Data) :
        ICommand<IRunOutcome>;

    public sealed record DeleteById(TId Id) :
        ICommand<IRunOutcome>;
}
