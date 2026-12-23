using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using System.Text.Json.Serialization;

namespace InfinityLanguageStudio.Main.Shared.Queries;

public static class LessonTemplateQuery
{
    // "id" on the wire: the body shape of the IdRequest the Angular client sends.
    public sealed record GetByUserId([property: JsonPropertyName("id")] Guid UserId) :
        IQuery<IRunResult<LessonTemplateDto[]>>;
}
