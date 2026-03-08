using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<YearMonth>]
public static class YearMonthAssembler
{
    [MappingMethod]
    public static YearMonthDto ToDto(this YearMonth entity)
    {
        var dto = new YearMonthDto();

        InjectionUtil.InjectBySameName(dto, entity);

        return dto;
    }
}