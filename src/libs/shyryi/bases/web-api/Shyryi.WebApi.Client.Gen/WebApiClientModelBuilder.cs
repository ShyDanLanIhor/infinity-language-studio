using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shyryi.WebApi.Client.Gen.Entities;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

namespace Shyryi.WebApi.Client.Gen;

// Reads the contracts the same way WebApiContractUtil does on the server, so client and server agree on every endpoint.
internal static class WebApiClientModelBuilder
{
    private static readonly SymbolDisplayFormat TypeFormat = SymbolDisplayFormat.FullyQualifiedFormat
                                                                                .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    private static readonly WebApiClientsResult Empty = new(null, ImmutableArray<Diagnostic>.Empty);

    private sealed record KnownSymbols(
        INamedTypeSymbol? WebApiService,
        INamedTypeSymbol? Request,
        INamedTypeSymbol? Query,
        INamedTypeSymbol? IdempotentCommand,
        INamedTypeSymbol? PatchCommand,
        INamedTypeSymbol? RunOutcome,
        INamedTypeSymbol? RunResult,
        INamedTypeSymbol? Task,
        INamedTypeSymbol? CancellationToken)
    {
        public static KnownSymbols Resolve(Compilation compilation)
            => new(compilation.GetTypeByMetadataName("Shyryi.Shared.Base.IServices.IWebApiService"),
                   compilation.GetTypeByMetadataName("Shyryi.Extras.Mediator.Interfaces.IRequest`1"),
                   compilation.GetTypeByMetadataName("Shyryi.Extras.Mediator.Interfaces.IQuery`1"),
                   compilation.GetTypeByMetadataName("Shyryi.Extras.Mediator.Interfaces.IIdempotentCommand`1"),
                   compilation.GetTypeByMetadataName("Shyryi.Extras.Mediator.Interfaces.IPatchCommand`1"),
                   compilation.GetTypeByMetadataName("Shyryi.Essentials.OutcomeResult.Interfaces.IRunOutcome"),
                   compilation.GetTypeByMetadataName("Shyryi.Essentials.OutcomeResult.Interfaces.IRunResult`1"),
                   compilation.GetTypeByMetadataName("System.Threading.Tasks.Task`1"),
                   compilation.GetTypeByMetadataName("System.Threading.CancellationToken"));
    }

    public static WebApiClientsResult Build(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
    {
        var classSymbol = (INamedTypeSymbol)context.TargetSymbol;
        var classSyntax = (ClassDeclarationSyntax)context.TargetNode;
        var classLocation = classSyntax.Identifier.GetLocation();

        var isPartial = classSyntax.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PartialKeyword));
        if (!isPartial || !classSymbol.IsStatic || classSymbol.ContainingType is not null || classSymbol.IsGenericType)
        {
            return Failure(Diagnostic.Create(WebApiClientDiagnostics.MustBeStaticPartialTopLevel, classLocation, classSymbol.Name));
        }

        var attribute = context.Attributes.FirstOrDefault();
        if (attribute is null || attribute.ConstructorArguments.Length != 1 || attribute.ConstructorArguments[0].Kind != TypedConstantKind.Array)
        {
            return Empty;
        }

        var attributeLocation = attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation() ?? classLocation;
        var symbols = KnownSymbols.Resolve(context.SemanticModel.Compilation);

        var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
        var contracts = new List<WebApiContractModel>();
        var clientOwners = new Dictionary<string, string>();
        var requestOwners = new Dictionary<string, string>();

        var contractTypes = attribute.ConstructorArguments[0].Values
                                     .Select(value => value.Value as ITypeSymbol)
                                     .Distinct<ITypeSymbol?>(SymbolEqualityComparer.Default);

        foreach (var contractType in contractTypes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (contractType is not INamedTypeSymbol { TypeKind: TypeKind.Interface, IsGenericType: false } contract
             || symbols.WebApiService is null
             || !contract.AllInterfaces.Contains(symbols.WebApiService, SymbolEqualityComparer.Default))
            {
                diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.InvalidContract, attributeLocation, contractType?.ToDisplayString() ?? "null"));
                continue;
            }

            var contractName = contract.ToDisplayString();
            var serviceSegment = WebApiRouteNaming.GetServiceSegment(contract.Name);
            if (serviceSegment is null)
            {
                diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.InvalidRouteName, GetLocation(contract, attributeLocation), contract.Name, contractName));
                continue;
            }

            var clientName = WebApiRouteNaming.GetClientName(contract.Name);
            if (clientOwners.TryGetValue(clientName, out var otherContractName))
            {
                diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.DuplicateClientName, attributeLocation, otherContractName, contractName, clientName));
                continue;
            }

            clientOwners.Add(clientName, contractName);

            var operations = ImmutableArray.CreateBuilder<WebApiOperationModel>();
            var routes = new HashSet<string>();

            // Inherited contracts (IEntityCrudService<,>, info kinds) first, then the methods the contract declares itself.
            foreach (var declaringContract in contract.AllInterfaces.Append(contract))
            {
                foreach (var method in declaringContract.GetMembers().OfType<IMethodSymbol>())
                {
                    // Default implementations are helpers on top of the endpoints, not endpoints themselves.
                    if (method.MethodKind != MethodKind.Ordinary || method.IsStatic || !method.IsAbstract) continue;

                    var operation = BuildOperation(method, contractName, serviceSegment, symbols, GetLocation(method, attributeLocation), diagnostics);
                    if (operation is null) continue;

                    if (!routes.Add(operation.Route))
                    {
                        diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.DuplicateRoute, GetLocation(method, attributeLocation), contractName, operation.Route));
                        continue;
                    }

                    var operationName = $"{contractName}.{method.Name}";
                    if (requestOwners.TryGetValue(operation.RequestTypeName, out var otherOperationName))
                    {
                        diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.DuplicateRequest, GetLocation(method, attributeLocation), operation.RequestTypeName, otherOperationName, operationName));
                        continue;
                    }

                    requestOwners.Add(operation.RequestTypeName, operationName);
                    operations.Add(operation);
                }
            }

            contracts.Add(new WebApiContractModel(contract.ToDisplayString(TypeFormat), clientName, operations.ToImmutable()));
        }

        // Half a client would only add compile errors on top of the reported ones.
        if (diagnostics.Count > 0) return new WebApiClientsResult(null, diagnostics.ToImmutable());

        var namespaceName = classSymbol.ContainingNamespace.IsGlobalNamespace ? null : classSymbol.ContainingNamespace.ToDisplayString();

        return new WebApiClientsResult(new WebApiClientsModel(namespaceName, classSymbol.Name, contracts.ToImmutableArray()), ImmutableArray<Diagnostic>.Empty);
    }

    private static WebApiOperationModel? BuildOperation(IMethodSymbol method,
                                                        string contractName,
                                                        string serviceSegment,
                                                        KnownSymbols symbols,
                                                        Location location,
                                                        ImmutableArray<Diagnostic>.Builder diagnostics)
    {
        var parameters = method.Parameters;

        var hasValidParameters = parameters.Length is 1 or 2
                              && (parameters.Length == 1 || SymbolEqualityComparer.Default.Equals(parameters[1].Type, symbols.CancellationToken));
        if (!hasValidParameters
         || method.ReturnType is not INamedTypeSymbol { IsGenericType: true } returnType
         || !SymbolEqualityComparer.Default.Equals(returnType.OriginalDefinition, symbols.Task))
        {
            diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.InvalidMethodShape, location, method.Name, contractName));
            return null;
        }

        var requestType = parameters[0].Type;
        var responseType = returnType.TypeArguments[0];

        // Default equality ignores nullable annotations, as the runtime type check on the server does.
        var isRequestOfResponse = requestType.AllInterfaces.Any(interfaceType => SymbolEqualityComparer.Default.Equals(interfaceType.OriginalDefinition, symbols.Request)
                                                                              && SymbolEqualityComparer.Default.Equals(interfaceType.TypeArguments[0], responseType));
        if (!isRequestOfResponse)
        {
            diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.InvalidMethodShape, location, method.Name, contractName));
            return null;
        }

        string? valueTypeName;
        if (SymbolEqualityComparer.Default.Equals(responseType, symbols.RunOutcome))
        {
            valueTypeName = null;
        }
        else if (responseType is INamedTypeSymbol { IsGenericType: true } resultType && SymbolEqualityComparer.Default.Equals(resultType.OriginalDefinition, symbols.RunResult))
        {
            valueTypeName = resultType.TypeArguments[0].ToDisplayString(TypeFormat);
        }
        else
        {
            diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.UnsupportedResponse, location, method.Name, contractName, responseType.ToDisplayString()));
            return null;
        }

        var methodSegment = WebApiRouteNaming.FormatSegment(method.Name);
        if (methodSegment is null)
        {
            diagnostics.Add(Diagnostic.Create(WebApiClientDiagnostics.InvalidRouteName, location, method.Name, contractName));
            return null;
        }

        var cancellationTokenParameter = parameters.Length == 2 ? parameters[1] : null;

        return new WebApiOperationModel(MethodName: method.Name,
                                        ReturnTypeName: method.ReturnType.ToDisplayString(TypeFormat),
                                        RequestTypeName: requestType.ToDisplayString(TypeFormat),
                                        RequestParameterName: EscapeIdentifier(parameters[0].Name),
                                        CancellationTokenParameterName: cancellationTokenParameter is null ? null : EscapeIdentifier(cancellationTokenParameter.Name),
                                        CancellationTokenHasDefault: cancellationTokenParameter?.HasExplicitDefaultValue == true,
                                        HttpMethodName: GetHttpMethodName(requestType, symbols),
                                        Route: $"{serviceSegment}/{methodSegment}",
                                        ValueTypeName: valueTypeName);
    }

    // WebApiContractUtil.GetVerb: GET for a query without members, PATCH for a patch command,
    // PUT for any other idempotent command, POST otherwise.
    private static string GetHttpMethodName(ITypeSymbol requestType, KnownSymbols symbols)
    {
        if (Implements(requestType, symbols.Query) && !HasPublicInstanceProperties(requestType)) return "Get";

        if (Implements(requestType, symbols.PatchCommand)) return "Patch";

        if (Implements(requestType, symbols.IdempotentCommand)) return "Put";

        return "Post";
    }

    private static bool Implements(ITypeSymbol type, INamedTypeSymbol? genericInterface)
        => genericInterface is not null
        && type.AllInterfaces.Any(interfaceType => SymbolEqualityComparer.Default.Equals(interfaceType.OriginalDefinition, genericInterface));

    private static bool HasPublicInstanceProperties(ITypeSymbol type)
    {
        for (var current = type; current is not null && current.SpecialType != SpecialType.System_Object; current = current.BaseType)
        {
            var hasProperties = current.GetMembers()
                                       .OfType<IPropertySymbol>()
                                       .Any(property => !property.IsStatic && property.DeclaredAccessibility == Accessibility.Public);
            if (hasProperties) return true;
        }

        return false;
    }

    private static string EscapeIdentifier(string name)
        => SyntaxFacts.GetKeywordKind(name) == SyntaxKind.None ? name : "@" + name;

    // Contracts usually come from a referenced assembly and have no source location; the attribute stands in for them.
    private static Location GetLocation(ISymbol symbol, Location fallback)
        => symbol.Locations.FirstOrDefault(location => location.IsInSource) ?? fallback;

    private static WebApiClientsResult Failure(Diagnostic diagnostic)
        => new(null, ImmutableArray.Create(diagnostic));
}
