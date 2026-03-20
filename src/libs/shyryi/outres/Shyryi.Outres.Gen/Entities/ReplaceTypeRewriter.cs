using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Linq;

namespace Shyryi.Outres.Gen.Entities;

public class ReplaceTypeRewriter : CSharpSyntaxRewriter
{
    private readonly string oldTypeName;
    private readonly string newTypeName;

    public ReplaceTypeRewriter(string oldTypeName, string newTypeName)
    {
        this.oldTypeName = oldTypeName;
        this.newTypeName = newTypeName;
    }

    public override SyntaxNode VisitIdentifierName(IdentifierNameSyntax node)
    {
        if (node.Identifier.Text == oldTypeName)
        {
            return node.WithIdentifier(SyntaxFactory.Identifier(newTypeName));
        }
        return base.VisitIdentifierName(node);
    }

    public override SyntaxNode VisitConstructorDeclaration(ConstructorDeclarationSyntax node)
    {
        var newNode = node;
        if (node.Identifier.Text == oldTypeName)
        {
            newNode = node.WithIdentifier(SyntaxFactory.Identifier(newTypeName));
        }

        // Також обходимо параметри конструктора
        return base.VisitConstructorDeclaration(newNode);
    }

    public TypeSyntax ReplaceType(TypeSyntax type)
    {
        switch (type)
        {
            case IdentifierNameSyntax idName:
                if (idName.Identifier.Text == oldTypeName)
                    return SyntaxFactory.IdentifierName(newTypeName).WithTriviaFrom(type);
                break;

            case GenericNameSyntax genName:
                var newArgs = genName.TypeArgumentList.Arguments.Select(ReplaceType).ToArray();
                var replacedArgs = !newArgs.SequenceEqual(genName.TypeArgumentList.Arguments);

                if (replacedArgs || genName.Identifier.Text == oldTypeName)
                {
                    var newId = genName.Identifier.Text == oldTypeName
                        ? SyntaxFactory.Identifier(newTypeName)
                        : genName.Identifier;

                    return SyntaxFactory.GenericName(newId,
                        SyntaxFactory.TypeArgumentList(SyntaxFactory.SeparatedList(newArgs)))
                        .WithTriviaFrom(type);
                }
                break;

            case QualifiedNameSyntax qualifiedName:
                // Якщо є просторові імена, обходьте рекурсивно ліву та праву частину
                var newLeft = (NameSyntax)ReplaceType(qualifiedName.Left);
                var newRight = (SimpleNameSyntax)ReplaceType(qualifiedName.Right);
                if (newLeft != qualifiedName.Left || newRight != qualifiedName.Right)
                    return SyntaxFactory.QualifiedName(newLeft, newRight).WithTriviaFrom(type);
                break;
        }

        return type;
    }

    public override SyntaxNode VisitConversionOperatorDeclaration(ConversionOperatorDeclarationSyntax node)
    {
        var newReturnType = ReplaceType(node.Type);
        var newParameters = node.ParameterList.Parameters.Select(p => p.WithType(ReplaceType(p.Type)));

        var newBody = node.Body != null
            ? (BlockSyntax)VisitBlock(node.Body)
            : null;

        var newExpressionBody = node.ExpressionBody != null
            ? (ArrowExpressionClauseSyntax)VisitArrowExpressionClause(node.ExpressionBody)
            : null;

        return node.WithType(newReturnType)
                   .WithParameterList(SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(newParameters)))
                   .WithBody(newBody)
                   .WithExpressionBody(newExpressionBody);
    }


    public override SyntaxNode VisitOperatorDeclaration(OperatorDeclarationSyntax node)
    {
        var newReturnType = ReplaceType(node.ReturnType);
        var newParameters = node.ParameterList.Parameters.Select(p => p.WithType(ReplaceType(p.Type)));

        var newBody = node.Body != null
            ? (BlockSyntax)VisitBlock(node.Body)
            : null;

        var newExpressionBody = node.ExpressionBody != null
            ? (ArrowExpressionClauseSyntax)VisitArrowExpressionClause(node.ExpressionBody)
            : null;

        return node.WithReturnType(newReturnType)
                   .WithParameterList(SyntaxFactory.ParameterList(SyntaxFactory.SeparatedList(newParameters)))
                   .WithBody(newBody)
                   .WithExpressionBody(newExpressionBody);
    }

    public override SyntaxNode VisitObjectCreationExpression(ObjectCreationExpressionSyntax node)
    {
        var newType = ReplaceType(node.Type);
        if (ReferenceEquals(newType, node.Type))
            return node;
        return node.WithType(newType);
    }
}


