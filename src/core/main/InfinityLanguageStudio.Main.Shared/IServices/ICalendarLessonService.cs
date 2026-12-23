using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface ICalendarLessonService :
    IEntityCrudService<CalendarLessonDto, Guid>,
    INamableIdInfoService<CalendarLessonDto, Guid>
{
}
