using Shyryi.Shared.Base.Entities.Dtos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

// Mirrors the public members of IdentityRole<Guid>, so the JSON shape stays the same while clients do not depend on Identity.
public class AppRoleDto :
    IdDtoBase<Guid>
{
    public virtual string? Name { get; set; }

    public virtual string? NormalizedName { get; set; }

    public virtual string? ConcurrencyStamp { get; set; }
}
