using FluentAssertions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Shyryi.UI.MVVM.Base.Attributes;
using Shyryi.UI.MVVM.Gen;

namespace Shyryi.UI.MVVM.Tests.Drafts;

public class DtoDraftGenDiagnosticsTests
{
    [Fact]
    public void NonPartialDraft_ReportsSHIGEN001()
    {
        var diagnostics = RunGenerator("""
            using Shyryi.UI.MVVM.Base.Attributes;
            public class ItemDto { public string? Name { get; set; } }
            [DtoDraft(typeof(ItemDto))] public class ItemDraft { }
            """);

        diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "SHIGEN001");
    }

    [Fact]
    public void DtoWithoutParameterlessConstructor_ReportsSHIGEN003()
    {
        var diagnostics = RunGenerator("""
            using Shyryi.UI.MVVM.Base.Attributes;
            public class ItemDto { public ItemDto(string name) { Name = name; } public string Name { get; set; } }
            [DtoDraft(typeof(ItemDto))] public partial class ItemDraft { }
            """);

        diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "SHIGEN003");
    }

    [Fact]
    public void PropertyWithPrivateSetter_ReportsSHIGEN004_AndStillCompiles()
    {
        var (diagnostics, compilationErrors) = RunGeneratorAndCompile("""
            using Shyryi.UI.MVVM.Base.Attributes;
            public class ItemDto { public string? Name { get; set; } public int Version { get; private set; } }
            [DtoDraft(typeof(ItemDto))] public partial class ItemDraft { }
            """);

        diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "SHIGEN004" && diagnostic.Severity == DiagnosticSeverity.Warning);
        compilationErrors.Should().BeEmpty();
    }

    [Fact]
    public void DtoPropertyNamedLikeADraftMember_ReportsSHIGEN005()
    {
        var diagnostics = RunGenerator("""
            using Shyryi.UI.MVVM.Base.Attributes;
            public class ItemDto { public bool IsDirty { get; set; } }
            [DtoDraft(typeof(ItemDto))] public partial class ItemDraft { }
            """);

        diagnostics.Should().ContainSingle(diagnostic => diagnostic.Id == "SHIGEN005");
    }

    private static IReadOnlyList<Diagnostic> RunGenerator(string source) => RunGeneratorAndCompile(source).Diagnostics;

    private static (IReadOnlyList<Diagnostic> Diagnostics, IReadOnlyList<Diagnostic> CompilationErrors) RunGeneratorAndCompile(string source)
    {
        var compilation = CSharpCompilation.Create(
            "DraftTests",
            [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Latest))],
            GetReferences(),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        var driver = CSharpGeneratorDriver.Create(new DtoDraftGen())
                                          .RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

        var compilationErrors = outputCompilation.GetDiagnostics()
                                                 .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                                 .ToList();

        return (diagnostics, compilationErrors);
    }

    private static IEnumerable<MetadataReference> GetReferences()
    {
        var trustedAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);

        return trustedAssemblies.Append(typeof(DtoDraftAttribute).Assembly.Location)
                                .Distinct()
                                .Select(path => MetadataReference.CreateFromFile(path));
    }
}
