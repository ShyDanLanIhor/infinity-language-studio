using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using System.Text.Json.Serialization;

namespace InfinityLanguageStudio.Main.Shared.Queries;

// The wire names keep the IdRequest/DataRequest body shapes the Angular client sends.
public static class AppPersonQuery
{
    public sealed record GetByUserId([property: JsonPropertyName("id")] Guid UserId) :
        IQuery<IRunResult<AppPersonDto>>;

    public sealed record GetByRole([property: JsonPropertyName("data")] string RoleName) :
        IQuery<IRunResult<List<AppPersonDto>>>;
}
