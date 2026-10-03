using Microsoft.Extensions.DependencyInjection;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Infra.Base.Registrations;
using Shyryi.Shared.Base.IData;

namespace Shyryi.Infra.Base.Utils;

public static class EntityRegistrationUtil
{
    public static IServiceCollection AddEntities<TContext>(this IServiceCollection services, Action<EntityRegistry<TContext>> configure)
        where TContext : IDbDataContext
    {
        services.AddMediator();

        var registry = new EntityRegistry<TContext>();

        configure(registry);

        foreach (var registration in registry.Registrations)
        {
            registration.Apply(services);
        }

        return services;
    }
}
