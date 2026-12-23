using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Patching.Impl;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Commands;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.Queries;
using Shyryi.WebApi.Client.Entities.Options;
using Shyryi.WebApi.Client.Impl;
using Shyryi.WebApi.Client.Tests.Fakes;
using Shyryi.WebApi.Client.Utils;
using System.Net;
using System.Text.Json;

namespace Shyryi.WebApi.Client.Tests;

public class WebApiSenderTests
{
    private readonly FakeHttpMessageHandler _handler = new();

    private WebApiSender CreateSender()
    {
        var options = new WebApiSenderOptions();
        options.MapTestWebApiClients();
        options.MapResult<GetLegacyTestItems, TestItemDto[], IdRequest<Guid>>(HttpMethod.Post, "test-item/get-legacy", query => new IdRequest<Guid>(query.OwnerId));

        var httpClient = new HttpClient(_handler) { BaseAddress = new Uri("http://api.test/") };

        return new WebApiSender(httpClient, new WebApiEndpointMap(options));
    }

    private ITestItemService CreateClient() => new TestWebApiClients.TestItemServiceClient(CreateSender());

    [Fact]
    public async Task RetrieveById_IsPostedWithTheRequestAsBody()
    {
        var id = Guid.NewGuid();
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, $$$"""{"state":1,"message":"","value":{"id":"{{{id}}}","name":"Item"}}""");

        var result = await CreateClient().RetrieveById(new(id));

        _handler.Requests.Should().ContainSingle();
        var (method, uri, body) = _handler.Requests[0];
        method.Should().Be(HttpMethod.Post);
        uri.Should().Be(new Uri("http://api.test/test-item/retrieve-by-id"));
        body.Should().Be($$"""{"id":"{{id}}"}""");

        result.Should().BeOfType<SuccessOutres<TestItemDto?>>();
        result.Value!.Id.Should().Be(id);
        result.Value.Name.Should().Be("Item");
    }

    [Fact]
    public async Task RetrieveAll_IsAGetWithoutBody()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """{"state":1,"message":"","value":[]}""");

        var result = await CreateClient().RetrieveAll(new());

        _handler.Requests[0].Method.Should().Be(HttpMethod.Get);
        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/retrieve-all");
        _handler.Requests[0].Body.Should().BeNull();
        result.IsSuccessed().Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Commands_SendTheDtoAsData()
    {
        var dto = new TestItemDto { Id = Guid.NewGuid(), Name = "Item" };

        var result = await CreateClient().CreateOrUpdate(new(dto));

        _handler.Requests[0].Method.Should().Be(HttpMethod.Put);
        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/create-or-update");
        using var body = JsonDocument.Parse(_handler.Requests[0].Body!);
        var data = body.RootElement.GetProperty("data");
        data.GetProperty("id").GetGuid().Should().Be(dto.Id);
        data.GetProperty("name").GetString().Should().Be("Item");
        result.Should().BeOfType<SuccessOutres>();
    }

    [Fact]
    public async Task InfoQueries_UseTheInfoKindInTheRoute()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """{"state":1,"message":"","value":[]}""");

        await CreateClient().RetrieveAsNamedIdInfoAll(new());

        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/retrieve-as-named-id-info-all");
    }

    [Fact]
    public async Task Patch_SendsOnlyTheChangedProperties()
    {
        var dto = new TestItemDto { Id = Guid.NewGuid(), Name = "Renamed" };

        await CreateClient().Patch(new(dto.Id, ObjectPatch<TestItemDto>.FromObject(dto, [nameof(TestItemDto.Name)])));

        _handler.Requests[0].Method.Should().Be(HttpMethod.Patch);
        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/patch");
        _handler.Requests[0].Body.Should().Be($$$"""{"id":"{{{dto.Id}}}","data":{"name":"Renamed"}}""");
    }

    [Fact]
    public async Task Patch_SendsNullToClearAProperty()
    {
        var dto = new TestItemDto { Id = Guid.NewGuid(), Name = null };

        await CreateClient().Patch(new(dto.Id, ObjectPatch<TestItemDto>.FromObject(dto, [nameof(TestItemDto.Name)])));

        _handler.Requests[0].Body.Should().Be($$$"""{"id":"{{{dto.Id}}}","data":{"name":null}}""");
    }

    [Fact]
    public async Task ContractMethods_UseTheMethodNameAsRoute()
    {
        var ownerId = Guid.NewGuid();
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """{"state":1,"message":"","value":[]}""");

        await CreateClient().GetByOwner(new(ownerId));

        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/get-by-owner");
        _handler.Requests[0].Body.Should().Be($$"""{"ownerId":"{{ownerId}}"}""");
    }

    [Fact]
    public async Task ManualMappings_CanReshapeTheBody()
    {
        var ownerId = Guid.NewGuid();
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """{"state":1,"message":"","value":[]}""");

        await CreateSender().Send(new GetLegacyTestItems(ownerId));

        _handler.Requests[0].Uri!.AbsolutePath.Should().Be("/test-item/get-legacy");
        _handler.Requests[0].Body.Should().Be($$"""{"id":"{{ownerId}}"}""");
    }

    [Fact]
    public async Task NotFound_BecomesNotFoundOutres()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.NotFound, """{"state":2,"message":"Entity was not found"}""");

        var result = await CreateSender().Send(new EntityQuery<TestItemDto, Guid>.RetrieveById(Guid.NewGuid()));

        result.Should().BeOfType<NotFoundOutres<TestItemDto?>>();
        result.Message.Should().Be("Entity was not found");
    }

    [Fact]
    public async Task UnprocessableEntity_BecomesInvalidOutresWithValidationResults()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.UnprocessableEntity,
            """{"state":2,"message":"","validationResults":[{"errorMessage":"Name is required","memberNames":["Name"]}]}""");

        var result = await CreateSender().Send(new EntityCommand<TestItemDto, Guid>.Create(new TestItemDto()));

        var invalid = result.Should().BeOfType<InvalidOutres>().Subject;
        invalid.ValidationResults.Should().ContainSingle().Which.ErrorMessage.Should().Be("Name is required");
        invalid.ValidationResults[0].MemberNames.Should().Equal("Name");
    }

    [Fact]
    public async Task UnauthorizedWithoutBody_BecomesUnauthorizedOutres()
    {
        _handler.Respond = _ => new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Unauthorized" };

        var result = await CreateSender().Send(new EntityQuery<TestItemDto, Guid>.RetrieveAll());

        result.Should().BeOfType<UnauthorizedOutres<TestItemDto[]>>();
        result.Message.Should().Be("Unauthorized");
    }

    [Fact]
    public async Task ProblemDetails_BecomeAFailureWithTheirErrors()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.BadRequest,
            """{"title":"One or more validation errors occurred.","status":400,"errors":{"Data":["The Data field is required."]}}""");

        var result = await CreateSender().Send(new EntityCommand<TestItemDto, Guid>.Update(new TestItemDto()));

        result.Should().BeOfType<FailureOutres>();
        result.Message.Should().Be("One or more validation errors occurred. The Data field is required.");
    }

    [Fact]
    public async Task ServerErrorWithHtml_BecomesErrorOutresWithTheRawText()
    {
        _handler.Respond = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError) { Content = new StringContent("<h1>Boom</h1>") };

        var result = await CreateSender().Send(new EntityQuery<TestItemDto, Guid>.RetrieveAll());

        result.Should().BeOfType<ErrorOutres<TestItemDto[]>>();
        result.Message.Should().Be("<h1>Boom</h1>");
    }

    [Fact]
    public async Task ConnectionFailure_BecomesFailureOutres()
    {
        _handler.Respond = _ => throw new HttpRequestException("No connection could be made");

        var result = await CreateSender().Send(new EntityQuery<TestItemDto, Guid>.RetrieveAll());

        result.Should().BeOfType<FailureOutres<TestItemDto[]>>();
        result.Message.Should().Be("No connection could be made");
    }

    [Fact]
    public async Task UnmappedRequest_Throws()
    {
        var sender = CreateSender();

        var act = () => sender.Send(new UnmappedQuery());

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*No Web API endpoint*");
    }

    [Fact]
    public void GeneratedMapping_CoversEveryContractMethod()
    {
        var options = new WebApiSenderOptions();
        options.MapTestWebApiClients();

        var endpoints = new WebApiEndpointMap(options).Endpoints.Select(endpoint => $"{endpoint.Method} {endpoint.Route}");

        endpoints.Should().BeEquivalentTo(
            "GET test-item/retrieve-all", "GET test-item/retrieve-as-ids-all", "POST test-item/retrieve-by-ids", "POST test-item/retrieve-by-id",
            "POST test-item/create", "PUT test-item/update", "PUT test-item/create-or-update", "PUT test-item/delete-by-id", "PATCH test-item/patch",
            "GET test-item/retrieve-as-named-id-info-all", "POST test-item/retrieve-as-named-id-info-by-ids", "POST test-item/retrieve-as-named-id-info-by-id",
            "POST test-item/get-by-owner",
            "GET test-day/retrieve-all", "GET test-day/retrieve-as-ids-all", "POST test-day/retrieve-by-ids", "POST test-day/retrieve-by-id",
            "GET test-day/retrieve-as-provided-name-enumed-id-info-all", "POST test-day/retrieve-as-provided-name-enumed-id-info-by-ids",
            "POST test-day/retrieve-as-provided-name-enumed-id-info-by-id");
    }

    [Fact]
    public void MappingTheSameRequestTwice_Throws()
    {
        var options = new WebApiSenderOptions();
        options.MapTestWebApiClients();

        var act = () => options.MapTestWebApiClients();

        act.Should().Throw<InvalidOperationException>().WithMessage("*already mapped*");
    }

    [Fact]
    public async Task GeneratedClients_AreRegisteredAsTheContracts()
    {
        _handler.Respond = _ => FakeHttpMessageHandler.Json(HttpStatusCode.OK, """{"state":1,"message":"","value":[]}""");

        var services = new ServiceCollection();
        services.AddTestWebApiClients();
        services.AddWebApiSender(options =>
                 {
                     options.BaseAddress = new Uri("http://api.test");
                     options.MapTestWebApiClients();
                 })
                .ConfigurePrimaryHttpMessageHandler(() => _handler);

        await using var provider = services.BuildServiceProvider();
        var result = await provider.GetRequiredService<ITestDayService>().RetrieveAll(new());

        result.IsSuccessed().Should().BeTrue();
        _handler.Requests[0].Uri.Should().Be(new Uri("http://api.test/test-day/retrieve-all"));
    }
}
