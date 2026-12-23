using FluentAssertions;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using System.Net;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests;

// Who gets which role: the server decides, never the request of whoever signs up.
public sealed class AccountRoleTests :
    IClassFixture<AccountServer>
{
    private readonly AccountServer _server;

    private readonly string _userName = AccountServer.NewUserName();

    private readonly string _password = AccountServer.NewPassword();

    public AccountRoleTests(AccountServer server)
    {
        _server = server;
    }

    [Theory]
    [InlineData(null)]
    [InlineData(AppRole.Teacher)]
    [InlineData(AppRole.Administrator)]
    public async Task SignUp_WhateverRoleTheRequestNames_GivesTheStudentRole(string? role)
    {
        var response = await _server.PostAsync("account/sign-up", NewUser(role));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _server.FindRolesAsync(_userName)).Should().Equal(AppRole.Student);
    }

    [Fact]
    public async Task CreateUserByRole_WithoutSigningIn_IsUnauthorized()
    {
        var response = await _server.PostAsync("account/create-user-by-role", NewUser(AppRole.Teacher));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await _server.FindRolesAsync(_userName)).Should().BeNull("the user is not created");
    }

    [Fact]
    public async Task CreateUserByRole_ByStudent_IsForbidden()
    {
        var student = AccountServer.NewUserName();
        await _server.PostAsync("account/sign-up", new { username = student, email = $"{student}@example.test", password = _password });
        var token = await _server.SignInAsync(student, _password);

        var response = await _server.PostAsync("account/create-user-by-role", NewUser(AppRole.Administrator), token);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await _server.FindRolesAsync(_userName)).Should().BeNull("the user is not created");
    }

    [Fact]
    public async Task CreateUserByRole_ByAdministrator_GivesThatRole()
    {
        var token = await _server.SignInAsync(AccountServer.AdministratorName, AccountServer.AdministratorPassword);

        var response = await _server.PostAsync("account/create-user-by-role", NewUser(AppRole.Teacher), token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _server.FindRolesAsync(_userName)).Should().Equal(AppRole.Teacher);
    }

    [Fact]
    public async Task CreateUserByRole_UnknownRole_CreatesNobody()
    {
        var token = await _server.SignInAsync(AccountServer.AdministratorName, AccountServer.AdministratorPassword);

        var response = await _server.PostAsync("account/create-user-by-role", NewUser("Director"), token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _server.FindRolesAsync(_userName)).Should().BeNull("the user is not created");
    }

    private object NewUser(string? role)
        => role is null
         ? new { username = _userName, email = $"{_userName}@example.test", password = _password }
         : new { username = _userName, email = $"{_userName}@example.test", password = _password, role };
}
