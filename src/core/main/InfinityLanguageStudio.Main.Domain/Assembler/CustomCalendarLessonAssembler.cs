using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<CustomCalendarLesson>]
public static class CustomCalendarLessonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this CustomCalendarLessonDto dest, CustomCalendarLesson src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}