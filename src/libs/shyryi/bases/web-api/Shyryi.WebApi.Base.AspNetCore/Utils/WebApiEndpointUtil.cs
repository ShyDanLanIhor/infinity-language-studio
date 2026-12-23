using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Enums;
using Shyryi.Shared.Base.IServices;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Endpoints;
using Shyryi.WebApi.Base.AspNetCore.Entities.Options;
using System.Reflection;

namespace Shyryi.WebApi.Base.AspNetCore.Utils;

public static class WebApiEndpointUtil
{
    // Maps every method of the contract to "{service}/{method}"; the request goes through ISender to its handler.
    // Fails at startup when a request has no handler or an access rule names a method that is no endpoint (a default implementation).
    public static RouteGroupBuilder MapWebApiService<TService>(this IEndpointRouteBuilder endpoints, Action<WebApiServiceEndpointOptions<TService>>? configure = null)
        where TService : IWebApiService
    {
        var options = new WebApiServiceEndpointOptions<TService>();
        configure?.Invoke(options);

        var operations = WebApiContractUtil.GetOperations<TService>();
        ValidateMethodRules(typeof(TService), operations, options.MethodAccess.Keys);

        var serviceProviderIsService = endpoints.ServiceProvider.GetRequiredService<IServiceProviderIsService>();
        var group = endpoints.MapGroup(WebApiContractUtil.GetServiceRoute(typeof(TService)))
                             .WithTags(typeof(TService).Name);

        foreach (var operation in operations)
        {
            ValidateOperation(operation, serviceProviderIsService);

            var handlerType = typeof(WebApiEndpointHandler<,>).MakeGenericType(operation.RequestType, operation.ResponseType);
            var handler = (IWebApiEndpointHandler)Activator.CreateInstance(handlerType)!;

            var endpoint = group.MapMethods(operation.MethodRoute, [ToHttpMethod(operation.Verb)], handler.CreateDelegate(operation.HasBody))
                                .Produces(StatusCodes.Status200OK, operation.ResponseType);

            var access = options.MethodAccess.GetValueOrDefault(operation.Method) ?? options.Access;
            access?.ApplyTo(endpoint);
        }

        return group;
    }

    private static void ValidateMethodRules(Type serviceType, IReadOnlyList<WebApiOperationInfo> operations, IEnumerable<MethodInfo> ruleMethods)
    {
        var methodsWithoutEndpoint = ruleMethods.Where(method => operations.All(operation => operation.Method != method))
                                                .ToList();
        if (methodsWithoutEndpoint.Count > 0)
        {
            throw new InvalidOperationException($"The access rules of '{serviceType}' name method(s) without an endpoint: "
                                              + $"{string.Join(", ", methodsWithoutEndpoint.Select(method => $"'{method.DeclaringType?.Name}.{method.Name}'"))}.");
        }
    }

    private static void ValidateOperation(WebApiOperationInfo operation, IServiceProviderIsService serviceProviderIsService)
    {
        var endpointName = $"{operation.Verb.ToString().ToUpperInvariant()} {operation.Route} ({operation.ServiceType.Name}.{operation.Method.Name})";

        if (!typeof(IRunOutcome).IsAssignableFrom(operation.ResponseType))
        {
            throw new InvalidOperationException($"Endpoint {endpointName} returns '{operation.ResponseType}', but Web API endpoints return Outres ({nameof(IRunOutcome)} or IRunResult<T>).");
        }

        if (!operation.HasBody && operation.RequestType.GetConstructor(Type.EmptyTypes) is null)
        {
            throw new InvalidOperationException($"Endpoint {endpointName} has no body, so its request '{operation.RequestType}' needs a parameterless constructor.");
        }

        var handlerServiceType = MediatorUtil.GetRequestHandlerServiceType(operation.RequestType);
        if (!serviceProviderIsService.IsService(handlerServiceType))
        {
            throw new InvalidOperationException($"Endpoint {endpointName} has no handler for '{operation.RequestType}'. "
                                              + "Register the entity with AddEntities (with enough access and the right info kind) or add a handler to AddMediator.");
        }
    }

    private static string ToHttpMethod(WebApiVerb verb)
        => verb switch
        {
            WebApiVerb.Get => HttpMethods.Get,
            WebApiVerb.Post => HttpMethods.Post,
            WebApiVerb.Put => HttpMethods.Put,
            WebApiVerb.Patch => HttpMethods.Patch,
            _ => throw new ArgumentOutOfRangeException(nameof(verb), verb, null),
        };
}
