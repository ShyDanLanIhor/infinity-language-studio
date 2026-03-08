using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<DailyCalendarLesson>]
public static class DailyCalendarLessonAssembler
{
    [MappingMethod]
    public static DailyCalendarLessonDto ToDto(this DailyCalendarLesson entity)
    {
        var dto = new DailyCalendarLessonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}