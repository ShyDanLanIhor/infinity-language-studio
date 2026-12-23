using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace Shyryi.WebApi.Client.Gen.Entities;

// Type names are fully qualified with nullable annotations, ready to be emitted.
// ValueTypeName is the T of IRunResult<T>; it is null for endpoints that return IRunOutcome.
internal sealed record WebApiOperationModel(
    string MethodName,
    string ReturnTypeName,
    string RequestTypeName,
    string RequestParameterName,
    string? CancellationTokenParameterName,
    bool CancellationTokenHasDefault,
    string HttpMethodName,
    string Route,
    string? ValueTypeName);

internal sealed record WebApiContractModel(
    string ContractTypeName,
    string ClientName,
    ImmutableArray<WebApiOperationModel> Operations);

internal sealed record WebApiClientsModel(
    string? Namespace,
    string ClassName,
    ImmutableArray<WebApiContractModel> Contracts)
{
    public string HintName => Namespace is null ? $"{ClassName}.WebApiClients.g.cs" : $"{Namespace}.{ClassName}.WebApiClients.g.cs";
}

internal sealed record WebApiClientsResult(WebApiClientsModel? Model, ImmutableArray<Diagnostic> Diagnostics);
