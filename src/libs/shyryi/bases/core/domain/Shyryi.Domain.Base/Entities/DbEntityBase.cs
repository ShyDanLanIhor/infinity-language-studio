using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Interfaces.WithName;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Essentials.Utils.WithName;
using Shyryi.Shared.Base.Interfaces;
using System.Text;

namespace Shyryi.Domain.Base.Entities;

public abstract class DbEntityBase :
    IDbEntity,
    IValidatableDbEntity
{
    public virtual object ToObject() => this;

    public override string ToString()
    {
        var strBuilder = new StringBuilder(3);

        var idStr = this switch
        {
            IIdentifiable identifiable => identifiable.GetIdAsObject()?.ToString(),
            _ => null,
        };
        if (idStr.NotNullNorWhiteSpace())
        {
            strBuilder.Append($"[{idStr}]");
        }

        var nameStr = this switch
        {
            IPersonNaming personNaming => personNaming.GetFullName(),
            INameProvider nameProvider => nameProvider.GetName(),
            INamed named => named.Name,
            INamable namable => namable.Name,
            _ => GetType().Name,
        };
        if (nameStr.NotNullNorWhiteSpace())
        {
            if (strBuilder.Length > 0)
            {
                strBuilder.Append(" ");
            }

            strBuilder.Append(nameStr);
        }

        return strBuilder.ToString();
    }
}
