using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using System.Numerics;

namespace Shyryi.Shared.Base.Entities.Infos;

public sealed class EnumedIdInfo<TId, TEnum> :
    IdDtoBase<TId>,
    IEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public EnumedIdInfo() : base() { }

    public EnumedIdInfo(TId id) : base(id) { }

    public EnumedIdInfo(IEnumedIdentifiable<TId, TEnum> identifiable) :
        base(identifiable.Id) { }

    public EnumedIdInfo(INamedEnumedIdentifiable<TId, TEnum> identifiable) :
        base(identifiable.Id) { }
}
