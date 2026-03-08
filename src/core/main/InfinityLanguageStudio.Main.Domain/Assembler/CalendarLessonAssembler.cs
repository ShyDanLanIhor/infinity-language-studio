using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<CalendarLesson>]
public static class CalendarLessonAssembler
{
    [MappingMethod]
    public static CalendarLessonDto ToDto(this CalendarLesson entity)
    {
        var dto = new CalendarLessonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}