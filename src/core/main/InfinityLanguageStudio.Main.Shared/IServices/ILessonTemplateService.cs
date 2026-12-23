using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Shared.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface ILessonTemplateService :
    IEntityCrudService<LessonTemplateDto, Guid>,
    INamedIdInfoService<LessonTemplateDto, Guid>
{
    public Task<IRunResult<LessonTemplateDto[]>> GetByUserId(LessonTemplateQuery.GetByUserId request, CancellationToken cancellationToken = default);
}
