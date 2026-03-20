using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<CalendarLesson>]
public static class CalendarLessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this CalendarLessonDto dest, CalendarLesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}