using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<CalendarLesson>]
public static class WeeklyCalendarLessonAssembler
{
    [MappingMethod]
    public static WeeklyCalendarLessonDto ToDto(this WeeklyCalendarLesson entity)
    {
        var dto = new WeeklyCalendarLessonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}