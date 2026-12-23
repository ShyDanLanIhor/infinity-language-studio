using FluentAssertions;
using InfinityLanguageStudio.Service.WebApi.AspCore.Endpoints;
using InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.WebApi.Base.AspNetCore.Utils;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

// The contract endpoints must keep the HTTP surface of the entity controllers they replaced, so the Angular client keeps working.
public class IlsWebApiSurfaceTests
{
    private static readonly JsonSerializerOptions WebJsonOptions = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
    };

    private static readonly Lazy<IReadOnlyList<RouteEndpoint>> Endpoints = new(MapIlsEndpoints);

    // Program.cs without the database and Identity: mapping only checks that every request has a registered handler.
    private static IReadOnlyList<RouteEndpoint> MapIlsEndpoints()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Services.AddIlsHandlers();
        builder.Services.AddHttpContextCurrentUser();
        builder.Services.AddOutresActionResultProvider();
        builder.Services.AddAuthorization();

        var app = builder.Build();
        app.MapIlsWebApi();

        return ((IEndpointRouteBuilder)app).DataSources
                                           .SelectMany(dataSource => dataSource.Endpoints)
                                           .OfType<RouteEndpoint>()
                                           .ToList();
    }

    [Fact]
    public void Endpoints_MatchTheAngularSurface()
    {
        // Account and key-provider stay MVC controllers and are not part of the contracts.
        var expected = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "api-endpoints.txt"))
                           .Where(line => line.Length > 0)
                           .Select(line => line.Split(' '))
                           .Where(parts => !parts[1].StartsWith("Account/", StringComparison.Ordinal)
                                        && !parts[1].StartsWith("key-provider/", StringComparison.Ordinal))
                           .Select(parts => $"{parts[0]} {parts[1]} {DescribeWrapperBody(parts[2])}")
                           .ToList();

        var actual = Endpoints.Value.Select(endpoint => $"{GetVerb(endpoint)} {GetRoute(endpoint)} {DescribeBody(endpoint)}").ToList();

        actual.Should().BeEquivalentTo(expected);
        actual.Should().HaveCount(197);
    }

    [Fact]
    public void EveryEndpoint_HasExactlyOneAccessRule()
    {
        var endpointsWithoutOneRule = Endpoints.Value.Where(endpoint => CountAccessRules(endpoint) != 1)
                                                     .Select(GetRoute)
                                                     .ToList();

        endpointsWithoutOneRule.Should().BeEmpty();
    }

    [Fact]
    public void Access_KeepsTheControllerRules_ExceptLessonsByUser()
    {
        var mismatches = Endpoints.Value.Select(endpoint => (Route: GetRoute(endpoint), Access: DescribeAccess(endpoint)))
                                        .Where(endpoint => endpoint.Access != ExpectedAccess(endpoint.Route))
                                        .Select(endpoint => $"{endpoint.Route}: {endpoint.Access}, expected {ExpectedAccess(endpoint.Route)}")
                                        .ToList();

        mismatches.Should().BeEmpty();
    }

    private static string ExpectedAccess(string route)
        => route switch
        {
            // Was anonymous; now callers have to sign in, and students get only their own lessons (checked by the handler).
            "lesson/get-by-user-id" => "authenticated",
            _ when route.StartsWith("lesson/", StringComparison.Ordinal) => "roles:Teacher,Administrator",
            _ when route.StartsWith("lesson-template/", StringComparison.Ordinal) => "roles:Teacher,Administrator",
            "publication/get-all-published" => "anonymous",
            _ when route.StartsWith("publication/", StringComparison.Ordinal) => "roles:Administrator",
            _ when route.StartsWith("app-role/", StringComparison.Ordinal) => "roles:Administrator",
            _ => "anonymous",
        };

    private static int CountAccessRules(Endpoint endpoint)
        => endpoint.Metadata.GetOrderedMetadata<IAllowAnonymous>().Count + endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Count;

    private static string DescribeAccess(Endpoint endpoint)
    {
        if (endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null) return "anonymous";

        var authorizeData = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>();
        if (authorizeData.Count == 0) return "unspecified";

        return string.Join(" & ", authorizeData.Select(data => data.Roles is null ? "authenticated" : $"roles:{data.Roles}"));
    }

    private static string GetVerb(Endpoint endpoint)
        => endpoint.Metadata.GetRequiredMetadata<IHttpMethodMetadata>().HttpMethods.Single();

    private static string GetRoute(RouteEndpoint endpoint)
        => endpoint.RoutePattern.RawText!.TrimStart('/');

    // The request record is the body now, so only its JSON members have to match those of the old wrapper.
    private static string DescribeBody(Endpoint endpoint)
    {
        var requestType = endpoint.Metadata.GetMetadata<IAcceptsMetadata>()?.RequestType;
        if (requestType is null) return "-";

        var memberNames = WebJsonOptions.GetTypeInfo(requestType).Properties.Select(property => property.Name);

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
