using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shyryi.Extras.Mediator.Impl;
using Shyryi.Extras.Mediator.Interfaces;
using System.Reflection;

namespace Shyryi.Extras.Mediator.Utils;

public static class MediatorUtil
{
    public static IServiceCollection AddMediator(this IServiceCollection services, params Assembly[] handlerAssemblies)
    {
        services.TryAddScoped<ISender, Sender>();

        foreach (var assembly in handlerAssemblies)
        {
            services.AddRequestHandlersFromAssembly(assembly);
        }

        return services;
    }

    // Registers every concrete closed handler of the assembly; handlers registered later win on resolution.
    public static IServiceCollection AddRequestHandlersFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        var handlerTypes = assembly.GetTypes()
                                   .Where(type => type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false });

        foreach (var handlerType in handlerTypes)
        {
            foreach (var serviceType in GetRequestHandlerInterfaces(handlerType))
            {
                services.AddScoped(serviceType, handlerType);
            }
        }

        return services;
    }

    public static IServiceCollection AddPipelineBehavior(this IServiceCollection services, Type openBehaviorType)
    {
        if (!openBehaviorType.IsGenericTypeDefinition || !openBehaviorType.GetInterfaces().Any(IsPipelineBehaviorInterface))
        {
            throw new ArgumentException($"Behavior must be an open generic type implementing {typeof(IPipelineBehavior<,>).Name}.", nameof(openBehaviorType));
        }

        services.AddScoped(typeof(IPipelineBehavior<,>), openBehaviorType);

        return services;
    }

    public static IEnumerable<Type> GetRequestHandlerInterfaces(Type handlerType)
        => handlerType.GetInterfaces()
                      .Where(interfaceType => interfaceType.IsGenericType
                                           && interfaceType.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

    public static Type GetResponseType(Type requestType)
    {
        var requestInterface = requestType.GetInterfaces()
                                          .SingleOrDefault(interfaceType => interfaceType.IsGenericType
                                                                         && interfaceType.GetGenericTypeDefinition() == typeof(IRequest<>));
        if (requestInterface is null) throw new ArgumentException($"Type '{requestType}' does not implement {typeof(IRequest<>).Name} exactly once.", nameof(requestType));

        return requestInterface.GetGenericArguments()[0];
    }

    public static Type GetRequestHandlerServiceType(Type requestType)
        => typeof(IRequestHandler<,>).MakeGenericType(requestType, GetResponseType(requestType));

    public static bool IsCommand(Type requestType)
        => requestType.GetInterfaces()
                      .Any(interfaceType => interfaceType.IsGenericType
                                         && interfaceType.GetGenericTypeDefinition() == typeof(ICommand<>));

    public static bool IsQuery(Type requestType)
        => requestType.GetInterfaces()
                      .Any(interfaceType => interfaceType.IsGenericType
                                         && interfaceType.GetGenericTypeDefinition() == typeof(IQuery<>));

    public static bool IsIdempotentCommand(Type requestType)
        => requestType.GetInterfaces()
                      .Any(interfaceType => interfaceType.IsGenericType
                                         && interfaceType.GetGenericTypeDefinition() == typeof(IIdempotentCommand<>));

    public static bool IsPatchCommand(Type requestType)
        => requestType.GetInterfaces()
                      .Any(interfaceType => interfaceType.IsGenericType
                                         && interfaceType.GetGenericTypeDefinition() == typeof(IPatchCommand<>));

    private static bool IsPipelineBehaviorInterface(Type interfaceType)
        => interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>);
}
