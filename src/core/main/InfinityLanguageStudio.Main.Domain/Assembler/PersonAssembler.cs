using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Person>]
public static class PersonAssembler
{
    [MappingMethod]
    public static PersonDto ToDto(this Person entity)
    {
        var dto = new PersonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}
