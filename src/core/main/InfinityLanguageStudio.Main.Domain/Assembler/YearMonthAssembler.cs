using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<YearMonth>]
public static class YearMonthAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this YearMonthDto dest, YearMonth src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}