using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LearningGroup>]
public static class LearningGroupAssembler
{
    [MappingMethod]
    public static LearningGroupDto ToDto(this LearningGroup entity)
    {
        var dto = new LearningGroupDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}