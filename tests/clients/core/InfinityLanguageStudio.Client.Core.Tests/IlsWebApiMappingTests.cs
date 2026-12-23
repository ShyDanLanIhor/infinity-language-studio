using FluentAssertions;
using InfinityLanguageStudio.Client.Core;
using InfinityLanguageStudio.Main.Shared.IServices;
using Shyryi.Shared.Base.IServices;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Client.Entities.Options;
using Shyryi.WebApi.Client.Impl;
using Shyryi.WebApi.Client.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace InfinityLanguageStudio.Client.Core.Tests;

// Contract tests: the generated client must hit exactly the endpoints the server maps from the same contracts,
// and those must keep the surface the Angular client relies on.
public class IlsWebApiMappingTests
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
    };

    private static readonly Type[] Contracts = typeof(ILessonService).Assembly
                                                                     .GetTypes()
                                                                     .Where(type => type is { IsInterface: true, IsGenericType: false }
                                                                                 && typeof(IWebApiService).IsAssignableFrom(type))
                                                                     .ToArray();

    private static IReadOnlyCollection<IWebApiEndpoint> ClientEndpoints =>
        new WebApiEndpointMap(new WebApiSenderOptions().MapIlsWebApiClients()).Endpoints;

    [Fact]
    public void EveryContract_HasAGeneratedClient()
    {
        var clientContracts = typeof(IlsWebApiClients).GetNestedTypes()
                                                     .SelectMany(client => client.GetInterfaces())
                                                     .Where(Contracts.Contains)
                                                     .Distinct();

        Contracts.Should().HaveCount(16);
        clientContracts.Should().BeEquivalentTo(Contracts);
    }

    [Fact]
    public void ClientEndpoints_AreTheServerEndpoints()
    {
        // The server maps the contracts at runtime with WebApiContractUtil; the generator reproduces its naming at compile time.
        var serverEndpoints = Contracts.SelectMany(WebApiContractUtil.GetOperations)
                                       .Select(operation => $"{operation.Verb.ToString().ToUpperInvariant()} {operation.Route} {operation.RequestType}");

        var clientEndpoints = ClientEndpoints.Select(endpoint => $"{endpoint.Method.Method} {endpoint.Route} {endpoint.RequestType}");

        clientEndpoints.Should().BeEquivalentTo(serverEndpoints);
    }

    [Fact]
    public void ClientEndpoints_MatchTheAngularSurface()
    {
        // Account and key-provider are MVC controllers outside the contracts.
        var expected = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "api-endpoints.txt"))
                           .Where(line => line.Length > 0)
                           .Select(line => line.Split(' '))
                           .Where(parts => !parts[1].StartsWith("Account/", StringComparison.Ordinal)
                                        && !parts[1].StartsWith("key-provider/", StringComparison.Ordinal))
                           .Select(parts => $"{parts[0]} {parts[1]} {DescribeWrapperBody(parts[2])}")
                           .ToList();

        var actual = ClientEndpoints.Select(endpoint => $"{endpoint.Method.Method} {endpoint.Route} {DescribeBody(endpoint.BodyType)}").ToList();

        actual.Should().BeEquivalentTo(expected);
        actual.Should().HaveCount(197);
    }

    // The request record is the body, so only its JSON members have to match those of the old wrapper.
    private static string DescribeBody(Type? bodyType)
    {
        if (bodyType is null) return "-";

        var memberNames = WebJsonOptions.GetTypeInfo(bodyType).Properties.Select(property => property.Name);

        return $"{{{string.Join(",", memberNames)}}}";
    }

    private static string DescribeWrapperBody(string wrapperTypeName)
    {
        // Endpoints added after the snapshot list their JSON members directly, e.g. {id,data}.
        if (wrapperTypeName == "-" || wrapperTypeName.StartsWith('{')) return wrapperTypeName;

        return wrapperTypeName[..wrapperTypeName.IndexOf('<')] switch
        {
            "IdRequest" => "{id}",
            "IdsRequest" => "{ids}",
            "DataRequest" => "{data}",
            var name => throw new InvalidOperationException($"Unexpected body type '{name}' in the fixture."),
        };
    }
}
