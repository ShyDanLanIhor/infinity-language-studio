using InfinityLanguageStudio.Main.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Interfaces;

namespace InfinityLanguageStudio.Main.Infra.Entities;
public class AppRole :
    IdentityRole<Guid>,
    IIdentifiable<Guid>,
    IDbEntity
{
    public const string Administrator = nameof(ApplicationRole.Administrator);

    public const string Teacher = nameof(ApplicationRole.Teacher);

    public const string Student = nameof(ApplicationRole.Student);

    public const string Guest = nameof(ApplicationRole.Guest);

    public AppRole()
    {
    }

    public AppRole(string roleName) :
        base(roleName)
    {
    }
}
