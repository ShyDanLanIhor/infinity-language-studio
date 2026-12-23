using Microsoft.CodeAnalysis;

namespace Shyryi.WebApi.Client.Gen;

internal static class WebApiClientDiagnostics
{
    private const string Category = "Usage";

    public static readonly DiagnosticDescriptor MustBeStaticPartialTopLevel = new(
        id: "SHIGEN101",
        title: "Clients class must be a static partial top-level class",
        messageFormat: "Class '{0}' marked with [WebApiClients] must be a static partial non-generic top-level class",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidContract = new(
        id: "SHIGEN102",
        title: "Type is not a Web API contract",
        messageFormat: "Type '{0}' is not a Web API contract: it must be a non-generic interface derived from IWebApiService",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidMethodShape = new(
        id: "SHIGEN103",
        title: "Contract method has an unsupported shape",
        messageFormat: "Method '{0}' of '{1}' must look like 'Task<TResponse> {0}(TRequest request, CancellationToken cancellationToken = default)', where TRequest : IRequest<TResponse>",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor UnsupportedResponse = new(
        id: "SHIGEN105",
        title: "Contract method returns no Outres",
        messageFormat: "Method '{0}' of '{1}' returns '{2}', but Web API endpoints return IRunOutcome or IRunResult<T>",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidRouteName = new(
        id: "SHIGEN106",
        title: "Name cannot become a route segment",
        messageFormat: "'{0}' of '{1}' cannot become a route segment: route names are UpperCamelCase",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicateRoute = new(
        id: "SHIGEN107",
        title: "Contract maps a route twice",
        messageFormat: "Contract '{0}' has more than one endpoint with route '{1}'",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicateRequest = new(
        id: "SHIGEN108",
        title: "Request type is used by two endpoints",
        messageFormat: "Request '{0}' is used by both '{1}' and '{2}', but ISender sends a request type to one endpoint only",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DuplicateClientName = new(
        id: "SHIGEN109",
        title: "Two contracts would generate the same client",
        messageFormat: "Contracts '{0}' and '{1}' would both generate client '{2}'",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
