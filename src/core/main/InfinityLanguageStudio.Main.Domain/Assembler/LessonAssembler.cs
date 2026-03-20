using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Lesson>]
public static class LessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this LessonDto dest, Lesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}