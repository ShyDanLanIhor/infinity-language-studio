using Microsoft.AspNetCore.Identity;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Interfaces;

namespace InfinityLanguageStudio.Main.Infra.Entities;

public class AppUser :
    IdentityUser<Guid>,
    IProvidedNameIdentifiable<Guid>,
    IDbEntity
{
    public virtual AppPerson? Person { get; set; }

    public string GetName() => UserName ?? Id.ToString();
}
