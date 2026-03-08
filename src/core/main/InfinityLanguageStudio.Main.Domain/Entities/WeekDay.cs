using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Utils;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class WeekDay :
    DbEnumedIdEntityBase<int, DayOfWeek>,
    IProvidedNameEnumedIdentifiable<int, DayOfWeek>
{
    public virtual string GetName() => this.ToEnumValue().ToString();
}
