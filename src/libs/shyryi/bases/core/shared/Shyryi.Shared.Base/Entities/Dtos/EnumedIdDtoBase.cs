using Shyryi.Essentials.Interfaces.WithId;
using System.Numerics;

namespace Shyryi.Shared.Base.Entities.Dtos;

public abstract class EnumedIdDtoBase<TId, TEnum> :
    IdDtoBase<TId>,
    IEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public EnumedIdDtoBase() : base() { }

    public EnumedIdDtoBase(TId id) : base(id) { }
}
