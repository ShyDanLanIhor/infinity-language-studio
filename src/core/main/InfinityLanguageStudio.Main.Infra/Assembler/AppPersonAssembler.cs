using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppPerson>]
public static class AppPersonAssembler
{
    [MappingMethod]
    public static AppPersonDto ToDto(this AppPerson entity)
    {
        var dto = new AppPersonDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}
