using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Interfaces.WithName;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Essentials.Utils.WithName;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace Shyryi.Domain.Base.Entities;

public class DbEnumedIdEntityBase<TId, TEnum> :
    DbIdEntityBase<TId>,
    IEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [JsonPropertyOrder(0)]
    [DataMember(Order = 0)]
    public override TId Id { get; set; } = default!;

    public override string ToString()
    {
        var strBuilder = new StringBuilder($"[{Id.ToString()}]", 3);

        var nameStr = this switch
        {
            IPersonNaming personNaming => personNaming.GetFullName(),
            INameProvider nameProvider => nameProvider.GetName(),
            INamed named => named.Name,
            INamable namable => namable.Name,
            _ => this.ToEnumValue().ToString(),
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
