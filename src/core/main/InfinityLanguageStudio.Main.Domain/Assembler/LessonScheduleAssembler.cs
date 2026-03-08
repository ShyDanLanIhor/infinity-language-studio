using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LessonSchedule>]
public static class LessonScheduleAssembler
{
    [MappingMethod]
    public static LessonScheduleDto ToDto(this LessonSchedule entity)
    {
        var dto = new LessonScheduleDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}