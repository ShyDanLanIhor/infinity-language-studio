using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LessonTemplate>]
public static class LessonTemplateAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this LessonTemplateDto dest, LessonTemplate src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}