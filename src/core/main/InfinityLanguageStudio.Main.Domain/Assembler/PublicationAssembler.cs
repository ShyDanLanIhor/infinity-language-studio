using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Publication>]
public static class PublicationAssembler
{
    [MappingMethod]
    public static PublicationDto ToDto(this Publication entity)
    {
        var dto = new PublicationDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}
