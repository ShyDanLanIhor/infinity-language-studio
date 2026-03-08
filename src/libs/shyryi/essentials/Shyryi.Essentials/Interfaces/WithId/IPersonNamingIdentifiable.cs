using Shyryi.Essentials.Interfaces.WithName;

namespace Shyryi.Essentials.Interfaces.WithId;

public interface IPersonNamingIdentifiable<TId> :
    IIdentifiable<TId>,
    IPersonNaming
{
}
