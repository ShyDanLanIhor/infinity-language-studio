using FluentAssertions;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Endpoints;
using InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Commands;
using Shyryi.Shared.Base.Queries;
using Shyryi.WebApi.Base.AspNetCore.Utils;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

// One request through the real pipeline: body binding, ISender, Outres status codes and endpoint authorization.
public class WebApiEndpointPipelineTests
{
    [Fact]
    public async Task PostEndpoint_ReadsTheRequestFromTheBody_AndAnswersWithTheOutres()
    {
        await using var app = await StartAsync();
        var id = Guid.NewGuid();

        var response = await app.GetTestClient().PostAsJsonAsync("person/retrieve-by-id", new { id });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        json.RootElement.GetProperty("value").GetProperty("id").GetGuid().Should().Be(id);
    }

    [Fact]
    public async Task FailedOutres_KeepsItsStatusCode()
    {
        await using var app = await StartAsync();

        var response = await app.GetTestClient().PostAsJsonAsync("person/retrieve-by-id", new { id = Guid.Empty });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetEndpoint_NeedsNoBody()
    {
        await using var app = await StartAsync();

        var response = await app.GetTestClient().GetAsync("person/retrieve-all");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        json.RootElement.GetProperty("value").GetArrayLength().Should().Be(0);
    }

    [Fact]
    public async Task PatchEndpoint_ReadsOnlyThePropertiesTheBodyCarries()
    {
        await using var app = await StartAsync();
        var id = Guid.NewGuid();

        var response = await app.GetTestClient().PatchAsJsonAsync("person/patch", new { id, data = new { firstName = "Ann", lastName = (string?)null } });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var command = app.Services.GetRequiredService<PatchRecorder>().Command!;
        command.Id.Should().Be(id);
        command.Data.GetPatchingPropertyNames().Should().BeEquivalentTo(nameof(PersonDto.FirstName), nameof(PersonDto.LastName));
        command.Data.TryGetValue(person => person.FirstName, out var firstName).Should().BeTrue();
        firstName.Should().Be("Ann");
        command.Data.TryGetValue(person => person.LastName, out var lastName).Should().BeTrue();
        lastName.Should().BeNull();
    }

    [Fact]
    public async Task ProtectedEndpoint_RejectsAnonymousCallers()
    {
        await using var app = await StartAsync();

        var response = await app.GetTestClient().PostAsJsonAsync("lesson/get-by-user-id", new { id = Guid.NewGuid() });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task<WebApplication> StartAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();

        builder.Services.AddIlsHandlers();
        builder.Services.AddHttpContextCurrentUser();
        builder.Services.AddOutresActionResultProvider();
        builder.Services.AddAuthentication(NoUserAuthenticationHandler.SchemeName)
                        .AddScheme<AuthenticationSchemeOptions, NoUserAuthenticationHandler>(NoUserAuthenticationHandler.SchemeName, null);
        builder.Services.AddAuthorization();

        // Registered last, so they win over the database-backed handlers of AddIlsHandlers.
        builder.Services.AddScoped<IRequestHandler<EntityQuery<PersonDto, Guid>.RetrieveById, IRunResult<PersonDto?>>, PersonByIdHandler>();
        builder.Services.AddScoped<IRequestHandler<EntityQuery<PersonDto, Guid>.RetrieveAll, IRunResult<PersonDto[]>>, NoPersonsHandler>();
        builder.Services.AddSingleton<PatchRecorder>();
        builder.Services.AddScoped<IRequestHandler<EntityCommand<PersonDto, Guid>.Patch, IRunOutcome>, RecordingPatchHandler>();

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapIlsWebApi();

        await app.StartAsync();

        return app;
    }

    private sealed class PersonByIdHandler :
        IRequestHandler<EntityQuery<PersonDto, Guid>.RetrieveById, IRunResult<PersonDto?>>
    {
        public Task<IRunResult<PersonDto?>> Handle(EntityQuery<PersonDto, Guid>.RetrieveById request, CancellationToken cancellationToken)
        {
            IRunResult<PersonDto?> result = request.Id == Guid.Empty
                                          ? NotFoundOutres.WithMessage<PersonDto?>("No person.")
                                          : SuccessOutres.WithValue<PersonDto?>(new PersonDto { Id = request.Id });

            return Task.FromResult(result);
        }
    }

    private sealed class PatchRecorder
    {
        public EntityCommand<PersonDto, Guid>.Patch? Command { get; set; }
    }

    private sealed class RecordingPatchHandler :
        IRequestHandler<EntityCommand<PersonDto, Guid>.Patch, IRunOutcome>
    {
        private readonly PatchRecorder _recorder;

        public RecordingPatchHandler(PatchRecorder recorder)
        {
            _recorder = recorder;
        }

        public Task<IRunOutcome> Handle(EntityCommand<PersonDto, Guid>.Patch request, CancellationToken cancellationToken)
        {
            _recorder.Command = request;

            return Task.FromResult<IRunOutcome>(SuccessOutres.Empty());
        }
    }

    private sealed class NoPersonsHandler :
        IRequestHandler<EntityQuery<PersonDto, Guid>.RetrieveAll, IRunResult<PersonDto[]>>
    {
        public Task<IRunResult<PersonDto[]>> Handle(EntityQuery<PersonDto, Guid>.RetrieveAll request, CancellationToken cancellationToken)
            => Task.FromResult<IRunResult<PersonDto[]>>(SuccessOutres.WithValue(Array.Empty<PersonDto>()));
    }
}
