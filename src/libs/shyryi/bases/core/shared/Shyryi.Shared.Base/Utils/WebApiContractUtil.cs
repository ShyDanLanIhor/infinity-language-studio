using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Extras.TextFormatting.Impl;
using Shyryi.Extras.TextFormatting.Utils;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Enums;
using Shyryi.Shared.Base.IServices;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Shyryi.Shared.Base.Utils;

// Reads the endpoints of an IWebApiService contract. The server maps them at startup;
// the client generator applies the same naming rules at compile time.
public static class WebApiContractUtil
{
    private const string InterfacePrefix = "I";
    private const string ServiceSuffix = "Service";

    // "ILessonTemplateService" -> "lesson-template".
    public static string GetServiceRoute(Type serviceType)
    {
        var name = serviceType.Name;

        if (name.Length > InterfacePrefix.Length
         && name.StartsWith(InterfacePrefix, StringComparison.Ordinal)
         && char.IsUpper(name[InterfacePrefix.Length]))
        {
            name = name[InterfacePrefix.Length..];
        }

        if (name.Length > ServiceSuffix.Length && name.EndsWith(ServiceSuffix, StringComparison.Ordinal))
        {
            name = name[..^ServiceSuffix.Length];
        }

        return FormatRouteSegment(name);
    }

    // "RetrieveAsIdsAll" -> "retrieve-as-ids-all", the formatting the service-proxy controllers used for their routes.
    public static string FormatRouteSegment(string upperCamelCaseName)
    {
        var formatted = upperCamelCaseName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var formattedText)
                     && formattedText.TryFormatText(TextFormat.Existing.LowerCaseKebabCase, out var kebabText)
                      ? kebabText.Text : null;
        if (formatted is null) throw new ArgumentException($"Failed to format route segment '{upperCamelCaseName}'.", nameof(upperCamelCaseName));

        return formatted;
    }

    [RequiresUnreferencedCode("Reads the contract methods through reflection. Trimmed clients use the generated Web API clients instead.")]
    public static IReadOnlyList<WebApiOperationInfo> GetOperations<TService>()
        where TService : IWebApiService
        => GetOperations(typeof(TService));

    [RequiresUnreferencedCode("Reads the contract methods through reflection. Trimmed clients use the generated Web API clients instead.")]
    public static IReadOnlyList<WebApiOperationInfo> GetOperations(Type serviceType)
    {
        ValidateServiceType(serviceType);

        var serviceRoute = GetServiceRoute(serviceType);
        var operations = new List<WebApiOperationInfo>();
        var routes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Inherited contracts (IEntityCrudService<,>, info kinds) first, then the methods the service declares itself.
        foreach (var contractType in serviceType.GetInterfaces().Append(serviceType))
        {
            foreach (var method in contractType.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                // Default implementations are helpers on top of the endpoints, not endpoints themselves.
                if (!method.IsAbstract) continue;

                var operation = CreateOperation(serviceType, serviceRoute, method);
                if (!routes.Add(operation.Route))
                {
                    throw new InvalidOperationException($"Contract '{serviceType}' has more than one endpoint with route '{operation.Route}'.");
                }

                operations.Add(operation);
            }
        }

        return operations;
    }

    private static void ValidateServiceType(Type serviceType)
    {
        ArgumentNullException.ThrowIfNull(serviceType);

        if (!serviceType.IsInterface || !typeof(IWebApiService).IsAssignableFrom(serviceType))
        {
            throw new ArgumentException($"Type '{serviceType}' must be an interface derived from {nameof(IWebApiService)}.", nameof(serviceType));
        }

        if (serviceType.IsGenericType)
        {
            throw new ArgumentException($"Contract '{serviceType}' is generic and has no route of its own. "
                                      + "Declare a named contract instead, e.g. 'interface IPersonService : IEntityCrudService<PersonDto, Guid>'.", nameof(serviceType));
        }
    }

    private static WebApiOperationInfo CreateOperation(Type serviceType, string serviceRoute, MethodInfo method)
    {
        var parameters = method.GetParameters();

        var hasValidShape = parameters.Length is 1 or 2
                         && (parameters.Length == 1 || parameters[1].ParameterType == typeof(CancellationToken))
                         && method.ReturnType.IsGenericType
                         && method.ReturnType.GetGenericTypeDefinition() == typeof(Task<>);
        if (!hasValidShape)
        {
            throw CreateContractException(method, $"must look like 'Task<TResponse> {method.Name}(TRequest request, CancellationToken cancellationToken = default)'");
        }

        var requestType = parameters[0].ParameterType;
        var responseType = method.ReturnType.GetGenericArguments()[0];

        var isRequestOfResponse = requestType.GetInterfaces()
                                             .Any(interfaceType => interfaceType.IsGenericType
                                                                && interfaceType.GetGenericTypeDefinition() == typeof(IRequest<>)
                                                                && interfaceType.GetGenericArguments()[0] == responseType);
        if (!isRequestOfResponse)
        {
            throw CreateContractException(method, $"takes '{requestType}', which must implement IRequest<{responseType}>");
        }

        return new WebApiOperationInfo(serviceType, method, GetVerb(requestType), serviceRoute, FormatRouteSegment(method.Name), requestType, responseType);
    }

    // The request type says what the endpoint does:
    // - a query only reads, so it is a GET when there is nothing to send, and a POST with the request as the body otherwise;
    // - a patch command changes only what it carries, which is what PATCH means;
    // - any other idempotent command can be repeated safely, which is what PUT promises;
    // - any other command is a POST.
    public static WebApiVerb GetVerb(Type requestType)
    {
        if (MediatorUtil.IsQuery(requestType) && requestType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Length == 0) return WebApiVerb.Get;

        if (MediatorUtil.IsPatchCommand(requestType)) return WebApiVerb.Patch;

        if (MediatorUtil.IsIdempotentCommand(requestType)) return WebApiVerb.Put;

        return WebApiVerb.Post;
    }

    private static InvalidOperationException CreateContractException(MethodInfo method, string problem)
        => new($"Web API method '{method.DeclaringType}.{method.Name}' {problem}.");
}
