using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Shared.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface ILessonService :
    IEntityCrudService<LessonDto, Guid>,
    INamableIdInfoService<LessonDto, Guid>
{
    public Task<IRunResult<LessonDto[]>> GetByUserId(LessonQuery.GetByUserId request, CancellationToken cancellationToken = default);
}
