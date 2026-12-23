using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<WeeklyCalendarLesson>]
public static class WeeklyCalendarLessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this WeeklyCalendarLessonDto dest, WeeklyCalendarLesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}