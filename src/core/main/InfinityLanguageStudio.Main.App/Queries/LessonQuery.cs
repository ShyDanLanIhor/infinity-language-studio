using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;

namespace InfinityLanguageStudio.Main.App.Queries;

public static class LessonQuery
{
    public sealed record GetByUserId(Guid UserId) :
        IQuery<IRunResult<LessonDto[]>>;
}
