using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<MonthlyCalendarLesson>]
public static class MonthlyCalendarLessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this MonthlyCalendarLessonDto dest, MonthlyCalendarLesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}