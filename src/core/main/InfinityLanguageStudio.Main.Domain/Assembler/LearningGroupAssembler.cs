using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LearningGroup>]
public static class LearningGroupAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this LearningGroupDto dest, LearningGroup src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}