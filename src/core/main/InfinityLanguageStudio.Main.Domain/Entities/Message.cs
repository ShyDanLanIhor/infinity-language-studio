using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class Message :
    DbIdEntityBase<Guid>,
    INamableIdentifiable<Guid>,
    IDescribed
{
    public virtual string? Name { get; set; }

    public virtual string Description { get; set; } = null!;
}
