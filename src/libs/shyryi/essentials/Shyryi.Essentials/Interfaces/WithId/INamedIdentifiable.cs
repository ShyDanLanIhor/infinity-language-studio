using Shyryi.Essentials.Interfaces.WithName;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface INamedIdentifiable<TId> :
    IIdentifiable<TId>,
    INamed
{
}
