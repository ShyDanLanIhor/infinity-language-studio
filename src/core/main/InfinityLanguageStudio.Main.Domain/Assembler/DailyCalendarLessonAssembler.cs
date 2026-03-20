using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<DailyCalendarLesson>]
public static class DailyCalendarLessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this DailyCalendarLessonDto dest, DailyCalendarLesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}