using Shyryi.Essentials.Entities.Collections;
using Shyryi.Essentials.Enums;
using Shyryi.Essentials.Interfaces.WithName;

namespace Shyryi.Essentials.Utils.WithName;

public static class PersonNamingUtil
{
    public static string GetFullName(this IPersonNaming personNaming)
        => personNaming.GetDisplayName(DefaultFullNamePartList);

    public static string GetShortName(this IPersonNaming personNaming)
        => personNaming.GetDisplayName(DefaultShortNamePartList);

    public static string GetDisplayName(this IPersonNaming personNaming, PersonNamingPartList personNamingPartList)
        => personNamingPartList.GetName(personNaming);

    public static readonly PersonNamingPartList DefaultFullNamePartList = new()
    {
        new(PersonNamingPart.FirstName),
        new(PersonNamingPart.MiddleName, PersonNamingPart.PatronymicName, PersonNamingPart.MaidenName),
        new(PersonNamingPart.Prefix),
        new(PersonNamingPart.LastName),
        new(PersonNamingPart.Suffix),
    };

    public static readonly PersonNamingPartList DefaultShortNamePartList = new()
    {
        new(PersonNamingPart.Nickname, PersonNamingPart.FirstName),
    };

    public static string? GetNamingPartValue(this IPersonNaming personNaming, PersonNamingPart namingPart)
        => namingPart switch
        {
            PersonNamingPart.Nickname => personNaming.Nickname,
            PersonNamingPart.FirstName => personNaming.FirstName,
            PersonNamingPart.MiddleName => personNaming.MiddleName,
            PersonNamingPart.Prefix => personNaming.Prefix,
            PersonNamingPart.LastName => personNaming.LastName,
            PersonNamingPart.Suffix => personNaming.Suffix,
            PersonNamingPart.PatronymicName => personNaming.PatronymicName,
            PersonNamingPart.MaidenName => personNaming.MaidenName,
            _ => string.Empty,
        };
}
