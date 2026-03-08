using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppUser>]
public static class AppUserAssembler
{
    [MappingMethod]
    public static AppUserDto ToDto(this AppUser entity)
    {
        var dto = new AppUserDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}
