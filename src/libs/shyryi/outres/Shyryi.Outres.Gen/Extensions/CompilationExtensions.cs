using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace Shyryi.Outres.Gen.Extensions;

public static class CompilationExtensions
{
    public static INamedTypeSymbol GetNamedTypeSymbolByFileName(this Compilation compilation, string fileName)
    {
        var syntaxTree = compilation.SyntaxTrees.FirstOrDefault(st => st.FilePath == fileName);

        if (syntaxTree == null)
        {
            return null;
        }

        var root = syntaxTree.GetRoot() as CompilationUnitSyntax;
        var classDecl = root?.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();

        if (classDecl == null)
        {
            return null;
        }

        return compilation.GetSemanticModel(syntaxTree).GetDeclaredSymbol(classDecl) as INamedTypeSymbol;
    }
}
