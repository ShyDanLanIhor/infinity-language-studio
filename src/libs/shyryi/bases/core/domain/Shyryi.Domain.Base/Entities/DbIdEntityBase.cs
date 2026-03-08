using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Interfaces.WithName;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Essentials.Utils.WithName;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace Shyryi.Domain.Base.Entities;

public abstract class DbIdEntityBase<TId> :
    DbEntityBase,
    IIdentifiable<TId>
    where TId : notnull
{
    [Key]
    [JsonPropertyOrder(0)]
    [DataMember(Order = 0)]
    public virtual TId Id { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        return IdEntityEquals(obj as DbIdEntityBase<TId>);
    }

    protected bool IdEntityEquals(DbIdEntityBase<TId>? other)
    {
        if (other is null) return false;

        if (!Id.Equals(other.Id)) // most common case for sure
        {
            return false;
        }

        // Both entities are not saved:
        if (Id.Equals(default) && other.Equals(default))
        {
            // compare transient instances
            return ReferenceEquals(this, other);
        }

        // Id is already the same - return true if both are the same type
        return GetType() == other.ToObject().GetType();
    }

    public override int GetHashCode() => (Id.Equals(default)) ? base.GetHashCode() : Id.GetHashCode();

    public static bool operator ==(DbIdEntityBase<TId> x, DbIdEntityBase<TId> y)
    {
        // By default, == and Equals compares references. In order to 
        // maintain these semantics with entities, we need to compare by 
        // identity value. The Equals(x, y) override is used to guard 
        // against null values; it then calls EntityEquals().
        return Equals(x, y);
    }

    // Maintain inequality operator semantics for entities. 
    public static bool operator !=(DbIdEntityBase<TId> x, DbIdEntityBase<TId> y) => !(x == y);

    public override string ToString()
    {
        var strBuilder = new StringBuilder($"[{Id.ToString()}]", 3);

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