using System.Numerics;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface IEnumedIdentifiable<TId, TEnum> :
    IIdentifiable<TId>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
}
