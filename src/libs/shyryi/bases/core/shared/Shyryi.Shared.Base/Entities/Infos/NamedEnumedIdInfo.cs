using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;
using System.Numerics;

namespace Shyryi.Shared.Base.Entities.Infos;

public sealed class NamedEnumedIdInfo<TId, TEnum> :
    EnumedIdDtoBase<TId, TEnum>,
    INamedEnumedIdentifiable<TId, TEnum>
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    public string Name { get; set; } = string.Empty;

    public NamedEnumedIdInfo() : base() { }

    public NamedEnumedIdInfo(TId id, string name) :
        base(id) => Name = name;

    public NamedEnumedIdInfo(INamedEnumedIdentifiable<TId, TEnum> enumedIdentifiable) :
        this(enumedIdentifiable.Id, enumedIdentifiable.Name) { }

    public NamedEnumedIdInfo(IProvidedNameEnumedIdentifiable<TId, TEnum> enumedIdentifiable) :
        this(enumedIdentifiable.Id, enumedIdentifiable.GetName()) { }
}
