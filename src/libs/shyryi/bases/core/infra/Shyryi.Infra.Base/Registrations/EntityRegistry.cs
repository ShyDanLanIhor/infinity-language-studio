using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Shared.Base.Enums;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Registrations;

public class EntityRegistry<TContext>
    where TContext : IDbDataContext
{
    private readonly List<IEntityRegistration> _registrations = new();

    internal IReadOnlyList<IEntityRegistration> Registrations => _registrations;

    public EntityRegistration<TContext, TEntity, TDto, TId> Add<TEntity, TDto, TId>(EntityAccess access = EntityAccess.Crud)
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {
        // Requests are keyed by DTO, so a second entity with the same DTO would silently steal its handlers.
        if (_registrations.Any(registration => registration.DtoType == typeof(TDto)))
        {
            throw new InvalidOperationException($"DTO '{typeof(TDto).Name}' is already registered; one DTO must map to exactly one entity.");
        }

        var registration = new EntityRegistration<TContext, TEntity, TDto, TId>(access);

        _registrations.Add(registration);

        return registration;
    }
}
