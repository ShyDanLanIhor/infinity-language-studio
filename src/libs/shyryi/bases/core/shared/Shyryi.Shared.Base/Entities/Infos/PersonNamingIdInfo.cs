using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace Shyryi.Shared.Base.Entities.Infos;

public class PersonNamingIdInfo<TId> :
    IdDtoBase<TId>,
    IPersonNamingIdentifiable<TId>
    where TId : notnull
{
    public PersonNamingIdInfo() : base() { }

    public PersonNamingIdInfo(IPersonNamingIdentifiable<TId> identifiable)
    {
        Id = identifiable.Id;
        Nickname = identifiable.Nickname;
        Prefix = identifiable.Prefix;
        FirstName = identifiable.FirstName;
        MiddleName = identifiable.MiddleName;
        LastName = identifiable.LastName;
        PatronymicName = identifiable.PatronymicName;
        MaidenName = identifiable.MaidenName;
        Suffix = identifiable.Suffix;
    }

    public string? Nickname { get; set; }

    public string? Prefix { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public string? PatronymicName { get; set; }

    public string? MaidenName { get; set; }

    public string? Suffix { get; set; }
}
