using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.Utils.Primitive;
using System.Numerics;

namespace Shyryi.Essentials.Utils;

public static class EnumBasedIdentifiableUtil
{
    public static TEnum ToEnumValue<TId, TEnum>(this IEnumedIdentifiable<TId, TEnum> identifiable)
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
        => EnumUtil.ToObject<TEnum>(identifiable.Id.ToInt32(null));
}
