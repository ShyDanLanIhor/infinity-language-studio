using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class AppPersonDto :
    PersonDto
{
    public virtual NamedIdInfo<Guid> User { get; set; } = null!;

    public virtual Guid UserId { get; set; }
}
