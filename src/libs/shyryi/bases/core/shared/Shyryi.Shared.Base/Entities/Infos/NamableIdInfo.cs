using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace Shyryi.Shared.Base.Entities.Infos;

public sealed class NamableIdInfo<TId> :
    IdDtoBase<TId>,
    INamableIdentifiable<TId>
    where TId : notnull
{
    public string? Name { get; set; }

    public NamableIdInfo() : base() { }

    public NamableIdInfo(TId id, string? name) :
        base(id) => Name = name;

    public NamableIdInfo(INamableIdentifiable<TId> source) :
        this(source.Id, source.Name) { }

    public NamableIdInfo(INamedIdentifiable<TId> identifiable) :
        this(identifiable.Id, identifiable.Name) { }

    public NamableIdInfo(IProvidedNameIdentifiable<TId> identifiable) :
        this(identifiable.Id, identifiable.GetName()) { }
}