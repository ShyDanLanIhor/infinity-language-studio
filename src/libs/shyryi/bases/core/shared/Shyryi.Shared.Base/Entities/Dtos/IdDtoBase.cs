using Shyryi.Essentials.Interfaces.WithId;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Shyryi.Shared.Base.Entities.Dtos;

public abstract class IdDtoBase<TId> :
    IIdentifiable<TId>
    where TId : notnull
{
    [JsonPropertyOrder(0)]
    [DataMember(Order = 0)]
    public virtual TId Id { get; set; } = default!;

    public IdDtoBase() { }

    public IdDtoBase(TId id)
    {
        Id = id;
    }

    public override bool Equals(object? obj)
    {
        return IdEntityEquals(obj as IdDtoBase<TId>);
    }

    protected bool IdEntityEquals(IdDtoBase<TId>? other)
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
        return GetType() == other.AsObject().GetType();
    }

    public override int GetHashCode() => (Id.Equals(default)) ? base.GetHashCode() : Id.GetHashCode();

    public static bool operator ==(IdDtoBase<TId> x, IdDtoBase<TId> y)
    {
        // By default, == and Equals compares references. In order to 
        // maintain these semantics with entities, we need to compare by 
        // identity value. The Equals(x, y) override is used to guard 
        // against null values; it then calls EntityEquals().
        return Equals(x, y);
    }

    // Maintain inequality operator semantics for entities. 
    public static bool operator !=(IdDtoBase<TId> x, IdDtoBase<TId> y) => !(x == y);

    public virtual object AsObject() => this;
}