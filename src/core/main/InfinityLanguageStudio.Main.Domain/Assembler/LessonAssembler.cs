using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Lesson>]
public static class LessonAssembler
{
    [MappingMethod]
    public static LessonDto ToDto(this Lesson entity)
    {
        var dto = new LessonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}