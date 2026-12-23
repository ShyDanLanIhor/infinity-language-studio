using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface ILessonScheduleService :
    IEntityCrudService<LessonScheduleDto, Guid>,
    INamedIdInfoService<LessonScheduleDto, Guid>
{
}
