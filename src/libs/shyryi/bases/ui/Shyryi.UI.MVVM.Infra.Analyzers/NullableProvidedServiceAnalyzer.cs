using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Shyryi.UI.MVVM.Infra.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NullableProvidedServiceAnalyzer : DiagnosticAnalyzer
{
    public const string AttributeFullName = "Shyryi.UI.MVVM.Base.Attributes.NullableProvidedServiceAttribute";

    public static readonly DiagnosticDescriptor MustBeNullable = new(
        id: "SHI0001",
        title: "Property marked with [NullableProvidedService] must be nullable",
        messageFormat: "Property '{0}' marked with [NullableProvidedService] must be nullable (change type to '{1}?')",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Services provided via [NullableProvidedService] are optional and may be null at runtime when not registered in DI. The property type must be annotated as nullable.");

    public static readonly DiagnosticDescriptor MustHaveSetter = new(
        id: "SHI0002",
        title: "Property marked with [NullableProvidedService] must have a setter",
        messageFormat: "Property '{0}' marked with [NullableProvidedService] must have a setter (use 'init' or 'set')",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The VmFactory uses reflection to set the value; without a setter, injection is impossible.");

    public static readonly DiagnosticDescriptor ShouldBeInit = new(
        id: "SHI0003",
        title: "Property marked with [NullableProvidedService] should use 'init' setter",
        messageFormat: "Property '{0}' marked with [NullableProvidedService] should use 'init' instead of 'set' for post-construction immutability",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Using 'init' ensures the injected service cannot be reassigned after construction, matching the design intent.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(MustBeNullable, MustHaveSetter, ShouldBeInit);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
    }

    private static void AnalyzeProperty(SymbolAnalysisContext context)
    {
        var property = (IPropertySymbol)context.Symbol;

        if (!HasNullableProvidedServiceAttribute(property)) return;

        var location = property.Locations.FirstOrDefault() ?? Location.None;

        if (property.SetMethod is null)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                MustHaveSetter,
                location,
                property.Name));
            return;
        }

        if (!IsNullable(property.Type))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                MustBeNullable,
                location,
                property.Name,
                property.Type.ToDisplayString()));
        }

        if (!property.SetMethod.IsInitOnly)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                ShouldBeInit,
                location,
                property.Name));
        }
    }

    private static bool HasNullableProvidedServiceAttribute(IPropertySymbol property)
    {
        foreach (var attribute in property.GetAttributes())
        {
            if (attribute.AttributeClass?.ToDisplayString() == AttributeFullName)
                return true;
        }
        return false;
    }

    private static bool IsNullable(ITypeSymbol type)
    {
        if (type.IsReferenceType)
            return type.NullableAnnotation == NullableAnnotation.Annotated;

        return type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
    }
}
