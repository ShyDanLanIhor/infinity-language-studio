using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Person>]
public static class PersonAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this PersonDto dest, Person src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}
