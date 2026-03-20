using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Attributes;
using Shyryi.Shared.Base.Attributes.Assemblers;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Main.Domain.Assembler;

[AssemblerOf<Publication>]
public static class PublicationAssembler
{
    [DtoInjectionMethod]
    public static void InjectEntity(this PublicationDto dest, Publication src)
    {
        InjectionUtil.InjectBySameName(dest, src);
    }
}
