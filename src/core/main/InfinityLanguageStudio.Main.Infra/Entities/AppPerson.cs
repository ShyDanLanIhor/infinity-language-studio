using InfinityLanguageStudio.Main.Domain.Entities;

namespace InfinityLanguageStudio.Main.Infra.Entities;
public class AppPerson :
    Person
{
    public virtual AppUser User { get; set; } = null!;

    public virtual Guid UserId { get; set; }
}
