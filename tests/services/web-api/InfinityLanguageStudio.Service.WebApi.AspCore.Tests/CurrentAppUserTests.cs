using FluentAssertions;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using System.Net;
using System.Text.Json;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

public sealed class CurrentAppUserTests :
    IClassFixture<AccountServer>
{
    private readonly AccountServer _server;

    public CurrentAppUserTests(AccountServer server)
    {
        _server = server;
    }

    [Fact]
    public async Task GetCurrentAppUser_SignedIn_AnswersWithRolesAndWithoutThePasswordHash()
    {
        var token = await _server.SignInAsync(AccountServer.AdministratorName, AccountServer.AdministratorPassword);

        var response = await _server.GetAsync("account/get-current-app-user", token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var user = json.RootElement.GetProperty("value");

        user.TryGetProperty("passwordHash", out _).Should().BeFalse("the Identity entity never reaches a client");
        user.GetProperty("userName").GetString().Should().Be(AccountServer.AdministratorName);
        user.GetProperty("roles").EnumerateArray().Select(role => role.GetString()).Should().Equal(AppRole.Administrator);
    }
}
