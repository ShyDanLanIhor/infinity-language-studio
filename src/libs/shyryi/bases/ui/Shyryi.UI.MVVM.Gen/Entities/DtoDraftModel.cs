using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace Shyryi.UI.MVVM.Gen.Entities;

internal enum DraftCollectionKind
{
    None,
    List,
    Array,
}

// TypeName and ElementTypeName are fully qualified with nullable annotations, ready to be emitted.
internal sealed record DraftPropertyModel(
    string Name,
    string TypeName,
    string FieldName,
    DraftCollectionKind CollectionKind,
    string? ElementTypeName,
    bool IsNullable);

internal sealed record DtoDraftModel(
    string? Namespace,
    string ClassName,
    string DtoTypeName,
    ImmutableArray<DraftPropertyModel> Properties)
{
    public string DraftTypeName => Namespace is null ? $"global::{ClassName}" : $"global::{Namespace}.{ClassName}";

    public string HintName => Namespace is null ? $"{ClassName}.DtoDraft.g.cs" : $"{Namespace}.{ClassName}.DtoDraft.g.cs";
}

internal sealed record DtoDraftResult(DtoDraftModel? Model, ImmutableArray<Diagnostic> Diagnostics);
