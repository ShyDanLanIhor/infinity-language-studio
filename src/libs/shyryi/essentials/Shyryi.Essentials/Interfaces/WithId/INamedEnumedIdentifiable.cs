using Shyryi.Essentials.Interfaces.WithName;
using System.Numerics;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface INamedEnumedIdentifiable<TId, TEnum> :
    IEnumedIdentifiable<TId, TEnum>,
    INamed
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
}
