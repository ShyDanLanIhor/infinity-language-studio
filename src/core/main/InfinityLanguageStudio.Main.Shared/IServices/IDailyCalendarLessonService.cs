using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface IDailyCalendarLessonService :
    IEntityCrudService<DailyCalendarLessonDto, Guid>,
    INamableIdInfoService<DailyCalendarLessonDto, Guid>
{
}
