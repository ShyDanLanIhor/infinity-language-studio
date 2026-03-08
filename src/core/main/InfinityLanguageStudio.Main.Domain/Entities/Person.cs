using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithId;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class Person :
    DbIdEntityBase<Guid>,
    IPersonNamingIdentifiable<Guid>
{
    public virtual string? Nickname { get; set; }

    public virtual string? Prefix { get; set; }

    public virtual string? FirstName { get; set; }

    public virtual string? MiddleName { get; set; }

    public virtual string? LastName { get; set; }

    public virtual string? PatronymicName { get; set; }

    public virtual string? MaidenName { get; set; }

    public virtual string? Suffix { get; set; }
}
