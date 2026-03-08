using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace Shyryi.Shared.Base.Entities.Infos;

public sealed class NamedIdInfo<TId> :
    IdDtoBase<TId>,
    INamedIdentifiable<TId>
    where TId : notnull
{
    public string Name { get; set; } = string.Empty;

    public NamedIdInfo() : base() { }

    public NamedIdInfo(TId id, string name) :
        base(id) => Name = name;

    public NamedIdInfo(INamedIdentifiable<TId> identifiable) :
        this(identifiable.Id, identifiable.Name) { }

    public NamedIdInfo(IProvidedNameIdentifiable<TId> identifiable) :
        this(identifiable.Id, identifiable.GetName()) { }
}
