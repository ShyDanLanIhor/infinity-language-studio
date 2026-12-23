using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppUser>]
public static class AppUserAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this AppUserDto dest, AppUser src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }

    public static AppUserDto ToDto(this AppUser src)
    {
        var dest = new AppUserDto();

        dest.InjectEntity(src);

        return dest;
    }
}
