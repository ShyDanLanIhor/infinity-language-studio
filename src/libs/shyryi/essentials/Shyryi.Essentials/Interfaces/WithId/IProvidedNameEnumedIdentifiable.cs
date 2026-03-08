using Shyryi.Essentials.Interfaces.WithName;
using System.Numerics;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface IProvidedNameEnumedIdentifiable<TId, TEnum> :
    IEnumedIdentifiable<TId, TEnum>,
    INameProvider
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
}
