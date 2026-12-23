using Microsoft.CodeAnalysis;

namespace Shyryi.UI.MVVM.Gen;

internal static class DtoDraftDiagnostics
{
    private const string Category = "Usage";

    public static readonly DiagnosticDescriptor MustBePartial = new(
        id: "SHIGEN001",
        title: "Draft class must be partial",
        messageFormat: "Class '{0}' marked with [DtoDraft] must be declared partial",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor MustBeTopLevelNonGeneric = new(
        id: "SHIGEN002",
        title: "Draft class must be a non-generic top-level class",
        messageFormat: "Class '{0}' marked with [DtoDraft] must be a non-generic top-level class",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidDto = new(
        id: "SHIGEN003",
        title: "DTO cannot be drafted",
        messageFormat: "Type '{0}' cannot be drafted: it must be a non-abstract class with a public parameterless constructor",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor PropertyNotCopied = new(
        id: "SHIGEN004",
        title: "DTO property is not copied to the draft",
        messageFormat: "Property '{0}' of '{1}' has a non-public setter, so it is not part of the draft and ToDto leaves it at its default",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ReservedPropertyName = new(
        id: "SHIGEN005",
        title: "DTO property conflicts with a draft member",
        messageFormat: "Property '{0}' of '{1}' conflicts with a member of DtoDraftBase",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);
}
