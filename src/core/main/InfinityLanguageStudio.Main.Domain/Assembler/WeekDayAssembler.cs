using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<WeekDay>]
public static class WeekDayAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this WeekDayDto dest, WeekDay src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}