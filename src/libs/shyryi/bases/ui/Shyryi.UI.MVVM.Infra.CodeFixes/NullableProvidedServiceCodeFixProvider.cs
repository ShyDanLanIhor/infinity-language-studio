using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shyryi.UI.MVVM.Infra.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(NullableProvidedServiceCodeFixProvider))]
[Shared]
public sealed class NullableProvidedServiceCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds { get; } =
        ImmutableArray.Create(
            NullableProvidedServiceAnalyzer.MustBeNullable.Id,
            NullableProvidedServiceAnalyzer.MustHaveSetter.Id,
            NullableProvidedServiceAnalyzer.ShouldBeInit.Id);

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null) return;

        foreach (var diagnostic in context.Diagnostics)
        {
            var property = root.FindNode(diagnostic.Location.SourceSpan)
                .AncestorsAndSelf()
                .OfType<PropertyDeclarationSyntax>()
                .FirstOrDefault();

            if (property is null) continue;

            if (diagnostic.Id == NullableProvidedServiceAnalyzer.MustBeNullable.Id)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: "Make property nullable (add '?')",
                        createChangedDocument: ct => MakeNullableAsync(context.Document, property, ct),
                        equivalenceKey: "SHI0001_MakeNullable"),
                    diagnostic);
            }
            else if (diagnostic.Id == NullableProvidedServiceAnalyzer.MustHaveSetter.Id)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: "Add 'init' setter",
                        createChangedDocument: ct => AddInitSetterAsync(context.Document, property, ct),
                        equivalenceKey: "SHI0002_AddInitSetter"),
                    diagnostic);
            }
            else if (diagnostic.Id == NullableProvidedServiceAnalyzer.ShouldBeInit.Id)
            {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        title: "Replace 'set' with 'init'",
                        createChangedDocument: ct => ReplaceSetWithInitAsync(context.Document, property, ct),
                        equivalenceKey: "SHI0003_ReplaceSetWithInit"),
                    diagnostic);
            }
        }
    }

    private static async Task<Document> MakeNullableAsync(
        Document document,
        PropertyDeclarationSyntax property,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null) return document;

        var originalType = property.Type;
        var nullableType = SyntaxFactory.NullableType(originalType.WithoutTrailingTrivia())
            .WithTriviaFrom(originalType);

        var newProperty = property.WithType(nullableType);
        var newRoot = root.ReplaceNode(property, newProperty);
        return document.WithSyntaxRoot(newRoot);
    }

    private static async Task<Document> AddInitSetterAsync(
        Document document,
        PropertyDeclarationSyntax property,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null) return document;

        var initAccessor = SyntaxFactory.AccessorDeclaration(SyntaxKind.InitAccessorDeclaration)
            .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken));

        PropertyDeclarationSyntax newProperty;
        if (property.AccessorList is not null)
        {
            var newAccessors = property.AccessorList.Accessors.Add(initAccessor);
            newProperty = property.WithAccessorList(property.AccessorList.WithAccessors(newAccessors));
        }
        else if (property.ExpressionBody is not null)
        {
            var getAccessor = SyntaxFactory.AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(property.ExpressionBody.Expression))
                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken));

            var accessorList = SyntaxFactory.AccessorList(SyntaxFactory.List(new[] { getAccessor, initAccessor }));

            newProperty = property
                .WithExpressionBody(null)
                .WithSemicolonToken(default)
                .WithAccessorList(accessorList);
        }
        else
        {
            return document;
        }

        var newRoot = root.ReplaceNode(property, newProperty);
        return document.WithSyntaxRoot(newRoot);
    }

    private static async Task<Document> ReplaceSetWithInitAsync(
        Document document,
        PropertyDeclarationSyntax property,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null) return document;

        var setAccessor = property.AccessorList?.Accessors
            .FirstOrDefault(a => a.IsKind(SyntaxKind.SetAccessorDeclaration));
        if (setAccessor is null) return document;

        var initAccessor = SyntaxFactory.AccessorDeclaration(
                kind: SyntaxKind.InitAccessorDeclaration,
                attributeLists: setAccessor.AttributeLists,
                modifiers: setAccessor.Modifiers,
                keyword: SyntaxFactory.Token(SyntaxKind.InitKeyword),
                body: setAccessor.Body,
                expressionBody: setAccessor.ExpressionBody,
                semicolonToken: setAccessor.SemicolonToken)
            .WithTriviaFrom(setAccessor);

        var newRoot = root.ReplaceNode(setAccessor, initAccessor);
        return document.WithSyntaxRoot(newRoot);
    }
}
