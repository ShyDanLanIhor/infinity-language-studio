using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Infra.Assembler;

[AssemblerOf<AppPerson>]
public static class AppPersonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this AppPersonDto dest, AppPerson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}
