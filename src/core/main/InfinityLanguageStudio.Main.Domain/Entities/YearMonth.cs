using Shyryi.Domain.Base.Entities;
using Shyryi.Essentials.Enums;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Utils;

namespace InfinityLanguageStudio.Main.Domain.Entities;

public class YearMonth :
    DbEnumedIdEntityBase<int, MonthOfYear>,
    IProvidedNameEnumedIdentifiable<int, MonthOfYear>
{
    public virtual string GetName() => this.ToEnumValue().ToString();
}
