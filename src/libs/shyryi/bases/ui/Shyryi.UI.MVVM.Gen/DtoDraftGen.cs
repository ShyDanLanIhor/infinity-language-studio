using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shyryi.UI.MVVM.Gen;

// Implements [DtoDraft(typeof(TDto))] partial classes: a tracked property per settable DTO property, built at
// compile time instead of a runtime proxy, so drafts work under AOT (iOS) and need no virtual DTO members.
[Generator]
public sealed class DtoDraftGen :
    IIncrementalGenerator
{
    private const string DtoDraftAttributeMetadataName = "Shyryi.UI.MVVM.Base.Attributes.DtoDraftAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var drafts = context.SyntaxProvider
                            .ForAttributeWithMetadataName(DtoDraftAttributeMetadataName,
                                                          predicate: static (node, _) => node is ClassDeclarationSyntax,
                                                          transform: static (attributeContext, cancellationToken) => DtoDraftModelBuilder.Build(attributeContext, cancellationToken));

        context.RegisterSourceOutput(drafts, static (sourceContext, result) =>
        {
            foreach (var diagnostic in result.Diagnostics)
            {
                sourceContext.ReportDiagnostic(diagnostic);
            }

            if (result.Model is { } model)
            {
                sourceContext.AddSource(model.HintName, DtoDraftEmitter.Emit(model));
            }
        });
    }
}
