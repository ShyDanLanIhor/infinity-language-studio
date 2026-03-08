using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<WeekDay>]
public static class WeekDayAssembler
{
    [MappingMethod]
    public static WeekDayDto ToDto(this WeekDay entity)
    {
        var dto = new WeekDayDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}