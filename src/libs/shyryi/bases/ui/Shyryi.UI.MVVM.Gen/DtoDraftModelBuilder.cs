using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Shyryi.UI.MVVM.Gen.Entities;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

namespace Shyryi.UI.MVVM.Gen;

internal static class DtoDraftModelBuilder
{
    private static readonly SymbolDisplayFormat TypeFormat = SymbolDisplayFormat.FullyQualifiedFormat
                                                                                .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    // Members of DtoDraftBase/IDtoDraftFactory that a DTO property would hide.
    private static readonly HashSet<string> ReservedNames = new()
    {
        "Original", "IsDirty", "DirtyProperties", "IsPropertyDirty", "ToDto", "AcceptChanges", "RejectChanges",
        "RestoreOriginal", "SetDraftProperty", "CreateCollection", "ResetCollection", "OnPropertyChanged", "PropertyChanged", "Create",
    };

    // Collection property types copied into an ObservableCollection<T>; ToDto turns them back into List<T> (or T[]).
    private static readonly HashSet<string> ListLikeDefinitions = new()
    {
        "System.Collections.Generic.List<T>",
        "System.Collections.Generic.IList<T>",
        "System.Collections.Generic.ICollection<T>",
        "System.Collections.Generic.IEnumerable<T>",
        "System.Collections.Generic.IReadOnlyList<T>",
        "System.Collections.Generic.IReadOnlyCollection<T>",
    };

    public static DtoDraftResult Build(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
    {
        var classSymbol = (INamedTypeSymbol)context.TargetSymbol;
        var classSyntax = (ClassDeclarationSyntax)context.TargetNode;
        var location = classSyntax.Identifier.GetLocation();

        if (!classSyntax.Modifiers.Any(modifier => modifier.IsKind(SyntaxKind.PartialKeyword)))
            return Failure(DtoDraftDiagnostics.MustBePartial, location, classSymbol.Name);

        if (classSymbol.ContainingType is not null || classSymbol.IsGenericType)
            return Failure(DtoDraftDiagnostics.MustBeTopLevelNonGeneric, location, classSymbol.Name);

        if (context.Attributes.FirstOrDefault()?.ConstructorArguments.FirstOrDefault().Value is not INamedTypeSymbol dtoType)
            return new DtoDraftResult(null, ImmutableArray<Diagnostic>.Empty);

        var hasPublicParameterlessConstructor = dtoType.InstanceConstructors.Any(constructor => constructor.Parameters.Length == 0
                                                                                            && constructor.DeclaredAccessibility == Accessibility.Public);
        if (dtoType.TypeKind != TypeKind.Class || dtoType.IsAbstract || !hasPublicParameterlessConstructor)
            return Failure(DtoDraftDiagnostics.InvalidDto, location, dtoType.ToDisplayString());

        var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
        var properties = new List<DraftPropertyModel>();

        foreach (var property in GetDtoProperties(dtoType))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (property.SetMethod is null) continue;

            if (property.SetMethod.DeclaredAccessibility != Accessibility.Public)
            {
                diagnostics.Add(Diagnostic.Create(DtoDraftDiagnostics.PropertyNotCopied, location, property.Name, dtoType.Name));
                continue;
            }

            if (ReservedNames.Contains(property.Name))
            {
                diagnostics.Add(Diagnostic.Create(DtoDraftDiagnostics.ReservedPropertyName, location, property.Name, dtoType.Name));
                return new DtoDraftResult(null, diagnostics.ToImmutable());
            }

            properties.Add(CreateProperty(property));
        }

        var namespaceName = classSymbol.ContainingNamespace.IsGlobalNamespace ? null : classSymbol.ContainingNamespace.ToDisplayString();
        var model = new DtoDraftModel(namespaceName, classSymbol.Name, dtoType.ToDisplayString(TypeFormat), properties.ToImmutableArray());

        return new DtoDraftResult(model, diagnostics.ToImmutable());
    }

    // Public readable instance properties, base types first; an override or a 'new' property replaces the base one.
    private static IEnumerable<IPropertySymbol> GetDtoProperties(INamedTypeSymbol dtoType)
    {
        var hierarchy = new List<INamedTypeSymbol>();
        for (var type = dtoType; type is not null && type.SpecialType != SpecialType.System_Object; type = type.BaseType)
        {
            hierarchy.Add(type);
        }

        var seen = new HashSet<string>();
        var mostDerived = new List<IPropertySymbol>();
        foreach (var type in hierarchy)
        {
            foreach (var member in type.GetMembers())
            {
                if (member is not IPropertySymbol { IsStatic: false, IsIndexer: false, DeclaredAccessibility: Accessibility.Public } property) continue;
                if (property.GetMethod is not { DeclaredAccessibility: Accessibility.Public }) continue;
                if (!seen.Add(property.Name)) continue;

                mostDerived.Add(property);
            }
        }

        var order = hierarchy.AsEnumerable().Reverse().ToList();
        return mostDerived.OrderBy(property => order.IndexOf(GetDeclaringRoot(property, hierarchy)));
    }

    // Keeps the base-first position of a property even when a derived type overrides it.
    private static INamedTypeSymbol GetDeclaringRoot(IPropertySymbol property, List<INamedTypeSymbol> hierarchy)
    {
        var root = property;
        while (root.OverriddenProperty is not null)
        {
            root = root.OverriddenProperty;
        }

        return hierarchy.FirstOrDefault(type => SymbolEqualityComparer.Default.Equals(type, root.ContainingType)) ?? property.ContainingType;
    }

    private static DraftPropertyModel CreateProperty(IPropertySymbol property)
    {
        var type = property.Type;
        var (collectionKind, elementType) = GetCollection(type);

        return new DraftPropertyModel(
            Name: property.Name,
            TypeName: type.ToDisplayString(TypeFormat),
            FieldName: "_" + char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1),
            CollectionKind: collectionKind,
            ElementTypeName: elementType?.ToDisplayString(TypeFormat),
            IsNullable: type.NullableAnnotation == NullableAnnotation.Annotated);
    }

    private static (DraftCollectionKind Kind, ITypeSymbol? ElementType) GetCollection(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol { Rank: 1 } array) return (DraftCollectionKind.Array, array.ElementType);

        if (type is INamedTypeSymbol { IsGenericType: true, TypeArguments.Length: 1 } named
         && ListLikeDefinitions.Contains(named.OriginalDefinition.ToDisplayString()))
        {
            return (DraftCollectionKind.List, named.TypeArguments[0]);
        }

        return (DraftCollectionKind.None, null);
    }

    private static DtoDraftResult Failure(DiagnosticDescriptor descriptor, Location location, params object[] arguments)
        => new(null, ImmutableArray.Create(Diagnostic.Create(descriptor, location, arguments)));
}
