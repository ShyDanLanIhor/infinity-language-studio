using Shyryi.Domain.Base.Attributes;
using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithDescription;
using Shyryi.Essentials.Interfaces.WithId;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class LearningGroup :
    DbIdEntityBase<Guid>,
    INamedIdentifiable<Guid>,
    IDescribable
{
    public virtual string Name { get; set; } = null!;

    public virtual string? Description { get; set; }

    [DbFK.M2M(InversePropertyName  = "TeachingGroups")]
    public virtual ICollection<Person> Teachers { get; set; } = [];

    [DbFK.M2M(InversePropertyName  = "LearningGroups")]
    public virtual ICollection<Person> Students { get; set; } = [];
}
