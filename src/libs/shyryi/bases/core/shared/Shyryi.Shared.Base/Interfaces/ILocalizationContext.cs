using Shyryi.Essentials.Entities.Collections;
using System.Globalization;

namespace Shyryi.Shared.Base.Interfaces;

public interface ILocalizationContext
{
    public CultureInfo Culture { get; set; }

    public PersonNamingPartList FullNameFormalNamingList { get; }
    public PersonNamingPartList FullNameCasualNamingList { get; }

    public PersonNamingPartList ShortNameFormalNamingList { get; }
    public PersonNamingPartList ShortNameCasualNamingList { get; }
}
