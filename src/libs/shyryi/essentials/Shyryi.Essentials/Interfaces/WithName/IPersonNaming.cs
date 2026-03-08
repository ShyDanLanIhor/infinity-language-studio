namespace Shyryi.Essentials.Interfaces.WithName;

public interface IPersonNaming
{
    string? Nickname { get; set; }

    string? Prefix { get; set; }

    string? FirstName { get; set; }

    string? MiddleName { get; set; }

    string? LastName { get; set; }

    string? PatronymicName { get; set; }

    string? MaidenName { get; set; }

    string? Suffix { get; set; }
}
