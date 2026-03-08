using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shyryi.Outres.Gen.Sources.Attributes;
using Shyryi.Outres.Gen.Sources.Classes;
using System.Collections.Immutable;
using System.Linq;

namespace Shyryi.Outres.Gen;
// OutresCtorNewUtilClassGenerator
[Generator]
public class OcnuGen :
    IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider
                              .CreateSyntaxProvider(predicate: static (node, _) => IsSyntaxTargetForGeneration(node),
                                                    transform: static (ctx, _) => GetSemanticTargetForGeneration(ctx))
                              .Where(m => m is not null);

        var compilation = context.CompilationProvider
                                 .Combine(provider.Collect());

        context.RegisterSourceOutput(compilation, Execute);
    }

    static bool IsSyntaxTargetForGeneration(SyntaxNode node)
    {
        var classSyntax = node as ClassDeclarationSyntax;

        if (classSyntax is null or { AttributeLists.Count: 0 })
        {
            return false;
        }

        var attributes = classSyntax.AttributeLists
                                    .SelectMany(list => list.Attributes)
                                    .ToList();

        if (attributes.Count is 0)
        {
            return false;
        }

        return true;
    }

    static ClassDeclarationSyntax GetSemanticTargetForGeneration(GeneratorSyntaxContext context)
    {
        var classDeclarationSyntax = (ClassDeclarationSyntax)context.Node;

        var attributeSyntaxes = classDeclarationSyntax.AttributeLists
                                                      .SelectMany(list => list.Attributes)
                                                      .ToList();

        var attributeSymbols = attributeSyntaxes.Select(syntax => context.SemanticModel
                                                                         .GetSymbolInfo(syntax)
                                                                         .Symbol)
                                                .Select(symbol => symbol as IMethodSymbol)
                                                .Where(symbol => symbol is not null)
                                                .ToList();

        var generateOutresCtorNewUtilAttribute = AttributeSources.GenerateCtorNewUtilAttribute
                                                                 .FirstOrDefaultIn(attributeSymbols);
        if (generateOutresCtorNewUtilAttribute is null)
        {
            return null;
        }

        var outresTemplateAttribute = AttributeSources.OutresTemplateAttribute
                                                      .FirstOrDefaultIn(attributeSymbols);
        if (outresTemplateAttribute is not null) return null;

        return classDeclarationSyntax;
    }

    private void Execute(SourceProductionContext context, (Compilation Left, ImmutableArray<ClassDeclarationSyntax> Right) tuple)
    {
        var (compilation, list) = tuple;

        foreach (var syntax in list)
        {
            var symbol = compilation.GetSemanticModel(syntax.SyntaxTree).GetDeclaredSymbol(syntax) as INamedTypeSymbol;

            var source = ClassSources.CtorNewUtilClass.GetSource(symbol);
            var fileName = ClassSources.CtorNewUtilClass.GetFileName(symbol);

            context.AddSource(fileName, source);
        }
    }
}