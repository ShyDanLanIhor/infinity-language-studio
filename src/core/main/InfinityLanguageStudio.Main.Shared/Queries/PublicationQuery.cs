using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;

namespace InfinityLanguageStudio.Main.Shared.Queries;

public static class PublicationQuery
{
    public sealed record GetAllPublished :
        IQuery<IRunResult<PublicationDto[]>>;
}
