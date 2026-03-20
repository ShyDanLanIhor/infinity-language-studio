using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<LessonSchedule>]
public static class LessonScheduleAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this LessonScheduleDto dest, LessonSchedule src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}