using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Entities.Dtos;

namespace Shyryi.Shared.Base.Entities.Infos;

public sealed class IdInfo<TId> :
    IdDtoBase<TId>
    where TId : notnull
{
    public IdInfo() : base() { }

    public IdInfo(TId id) : base(id) { }

    public IdInfo(IIdentifiable<TId> identifiable) : base(identifiable.Id) { }

    public IdInfo(INamedIdentifiable<TId> identifiable) : base(identifiable.Id) { }

    public IdInfo(INamableIdentifiable<TId> identifiable) : base(identifiable.Id) { }

    public IdInfo(IProvidedNameIdentifiable<TId> identifiable) : base(identifiable.Id) { }

    public IdInfo(IPersonNamingIdentifiable<TId> identifiable) : base(identifiable.Id) { }
}
