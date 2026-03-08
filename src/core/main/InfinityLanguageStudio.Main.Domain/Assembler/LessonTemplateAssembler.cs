using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LessonTemplate>]
public static class LessonTemplateAssembler
{
    [MappingMethod]
    public static LessonTemplateDto ToDto(this LessonTemplate entity)
    {
        var dto = new LessonTemplateDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}