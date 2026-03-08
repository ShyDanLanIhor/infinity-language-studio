using Shyryi.Essentials.Interfaces.WithName;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface INamableIdentifiable<TId> :
    IIdentifiable<TId>,
    INamable
{
}
