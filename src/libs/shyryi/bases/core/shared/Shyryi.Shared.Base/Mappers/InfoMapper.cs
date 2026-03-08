using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Infos;
using System.Numerics;

namespace Shyryi.Shared.Base.Mappers;

public static class InfoMapper
{
    public static IdInfo<TId> ToIdInfo<TId>(this IIdentifiable<TId> identifiable)
        where TId : notnull
        => new IdInfo<TId>(identifiable);

    public static NamedIdInfo<TId> ToNamedIdInfo<TId>(this INamedIdentifiable<TId> identifiable)
        where TId : notnull
        => new NamedIdInfo<TId>(identifiable);

    public static NamableIdInfo<TId> ToNamableIdInfo<TId>(this INamableIdentifiable<TId> identifiable)
        where TId : notnull
        => new NamableIdInfo<TId>(identifiable);

    public static NamableIdInfo<TId> ToNamableIdInfo<TId>(this INamedIdentifiable<TId> identifiable)
        where TId : notnull
        => new NamableIdInfo<TId>(identifiable);

    public static NamableIdInfo<TId> ToNamableIdInfo<TId>(this IProvidedNameIdentifiable<TId> identifiable)
        where TId : notnull
        => new NamableIdInfo<TId>(identifiable);

    public static NamedIdInfo<TId> ToProvidedNamedIdInfo<TId>(this IProvidedNameIdentifiable<TId> identifiable)
        where TId : notnull
        => new NamedIdInfo<TId>(identifiable);

    public static EnumedIdInfo<TId, TEnum> ToEnumedIdInfo<TId, TEnum>(this IEnumedIdentifiable<TId, TEnum> identifiable)
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
        => new EnumedIdInfo<TId, TEnum>(identifiable);

    public static NamedEnumedIdInfo<TId, TEnum> ToNamedEnumedIdInfo<TId, TEnum>(this INamedEnumedIdentifiable<TId, TEnum> identifiable)
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
        => new NamedEnumedIdInfo<TId, TEnum>(identifiable);

    public static NamedEnumedIdInfo<TId, TEnum> ToProvidedNameEnumedIdInfo<TId, TEnum>(this IProvidedNameEnumedIdentifiable<TId, TEnum> identifiable)
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
        => new NamedEnumedIdInfo<TId, TEnum>(identifiable);

    public static PersonNamingIdInfo<TId> ToPersonNamingIdInfo<TId>(this IPersonNamingIdentifiable<TId> identifiable)
        where TId : notnull
        => new PersonNamingIdInfo<TId>(identifiable);
}
