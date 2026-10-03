using InfinityLanguageStudio.Main.Infra.Dtos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;

namespace InfinityLanguageStudio.Main.Infra.Queries;

public static class AppPersonQuery
{
    public sealed record GetByUserId(Guid UserId) :
        IQuery<IRunResult<AppPersonDto>>;

    public sealed record GetByRole(string RoleName) :
        IQuery<IRunResult<List<AppPersonDto>>>;
}
