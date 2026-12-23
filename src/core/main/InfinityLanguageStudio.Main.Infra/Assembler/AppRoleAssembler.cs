using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppRole>]
public static class AppRoleAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this AppRoleDto dest, AppRole src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}
