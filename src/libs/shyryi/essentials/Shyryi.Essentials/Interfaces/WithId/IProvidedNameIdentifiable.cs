using Shyryi.Essentials.Interfaces.WithName;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface IProvidedNameIdentifiable<TId> :
    IIdentifiable<TId>,
    INameProvider
{
}
