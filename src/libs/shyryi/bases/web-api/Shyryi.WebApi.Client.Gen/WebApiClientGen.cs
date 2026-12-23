using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shyryi.WebApi.Client.Gen;

// Implements [WebApiClients(typeof(IMyService), ...)] static partial classes: a client per contract over ISender and the
// endpoint mapping of every request, with routes worked out at compile time. No runtime proxies or reflection, so it works under AOT (iOS).
[Generator]
public sealed class WebApiClientGen :
    IIncrementalGenerator
{
    private const string WebApiClientsAttributeMetadataName = "Shyryi.WebApi.Client.Attributes.WebApiClientsAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var clients = context.SyntaxProvider
                             .ForAttributeWithMetadataName(WebApiClientsAttributeMetadataName,
                                                           predicate: static (node, _) => node is ClassDeclarationSyntax,
                                                           transform: static (attributeContext, cancellationToken) => WebApiClientModelBuilder.Build(attributeContext, cancellationToken));

        context.RegisterSourceOutput(clients, static (sourceContext, result) =>
        {
            foreach (var diagnostic in result.Diagnostics)
            {
                sourceContext.ReportDiagnostic(diagnostic);
            }

            if (result.Model is { } model)
            {
                sourceContext.AddSource(model.HintName, WebApiClientEmitter.Emit(model));
            }
        });
    }
}
