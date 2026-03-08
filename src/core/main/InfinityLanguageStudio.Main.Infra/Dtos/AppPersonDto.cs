using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Infra.Dtos;

public class AppPersonDto :
    PersonDto
{
    public virtual NamedIdInfo<Guid> User { get; set; } = null!;

    public virtual Guid UserId { get; set; }
}
