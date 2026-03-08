using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<MonthlyCalendarLesson>]
public static class MonthlyCalendarLessonAssembler
{
    [MappingMethod]
    public static MonthlyCalendarLessonDto ToDto(this MonthlyCalendarLesson entity)
    {
        var dto = new MonthlyCalendarLessonDto();
        InjectionUtil.InjectBySameName(dto, entity);
        return dto;
    }
}