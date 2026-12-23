using Shyryi.WebApi.Client.Entities.Options;
using Shyryi.WebApi.Client.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Shyryi.WebApi.Client.Impl;

// Immutable snapshot of WebApiSenderOptions shared by every WebApiSender instance.
public sealed class WebApiEndpointMap
{
    private readonly Dictionary<Type, IWebApiEndpoint> _endpoints;

    public WebApiEndpointMap(WebApiSenderOptions options)
    {
        _endpoints = new Dictionary<Type, IWebApiEndpoint>(options.Endpoints);

        JsonSerializerOptions = options.JsonSerializerOptions;
        if (JsonSerializerOptions.TypeInfoResolver is null && !JsonSerializerOptions.IsReadOnly && JsonSerializer.IsReflectionEnabledByDefault)
        {
            JsonSerializerOptions.TypeInfoResolver = CreateReflectionResolver();
        }
    }

    public JsonSerializerOptions JsonSerializerOptions { get; }

    public IReadOnlyCollection<IWebApiEndpoint> Endpoints => _endpoints.Values;

    public bool TryGetEndpoint(Type requestType, [NotNullWhen(true)] out IWebApiEndpoint? endpoint)
        => _endpoints.TryGetValue(requestType, out endpoint);

    // Same approach as ASP.NET Core's JsonOptions: the trimmer removes this path when reflection-based serialization
    // is disabled, and an AOT app then supplies its own source-generated TypeInfoResolver.
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Guarded by JsonSerializer.IsReflectionEnabledByDefault.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Guarded by JsonSerializer.IsReflectionEnabledByDefault.")]
    private static IJsonTypeInfoResolver CreateReflectionResolver() => new DefaultJsonTypeInfoResolver();
}
