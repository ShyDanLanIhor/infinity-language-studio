using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class AppUserDto :
    IdDtoBase<Guid>,
    IProvidedNameIdentifiable<Guid>
{
    public virtual PersonNamingIdInfo<Guid>? Person { get; set; }

    public virtual string? UserName { get; set; }

    public virtual string? Email { get; set; }

    public virtual bool EmailConfirmed { get; set; }

    public virtual bool IsRolesLoaded { get; set; } = false;

    public virtual ICollection<string> Roles { get; set; } = [];

    public string GetName() => UserName ?? Id.ToString();
}
