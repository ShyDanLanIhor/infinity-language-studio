using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppRole>]
public static class AppRoleAssembler
{
    [MappingMethod]
    public static AppRoleDto ToDto(this AppRole entity)
    {
        var dto = new AppRoleDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}
