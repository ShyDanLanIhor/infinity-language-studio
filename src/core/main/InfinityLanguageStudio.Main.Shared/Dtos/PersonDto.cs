using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace InfinityLanguageStudio.Main.Shared.Dtos;

public class PersonDto :
    IdDtoBase<Guid>,
    IPersonNamingIdentifiable<Guid>
{
    public string? Nickname { get; set; }

    public string? Prefix { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public string? PatronymicName { get; set; }

    public string? MaidenName { get; set; }

    public string? Suffix { get; set; }
}
