using Microsoft.AspNetCore.Identity;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using Shyryi.Shared.Base.Entities.Infos;

namespace InfinityLanguageStudio.Main.Infra.Dtos;

public class AppUserDto :
    IdDtoBase<Guid>,
    IProvidedNameIdentifiable<Guid>
{
    public virtual PersonNamingIdInfo<Guid>? Person { get; set; }

    [ProtectedPersonalData]
    public virtual string? UserName { get; set; }


    [ProtectedPersonalData]
    public virtual string? Email { get; set; }


    [PersonalData]
    public virtual bool EmailConfirmed { get; set; }

    public virtual bool IsRolesLoaded { get; set; } = false;

    public virtual ICollection<string> Roles { get; set; } = [];

    public string GetName() => UserName ?? Id.ToString();
}
