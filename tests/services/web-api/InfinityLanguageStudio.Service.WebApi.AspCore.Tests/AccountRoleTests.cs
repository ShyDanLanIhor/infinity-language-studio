using FluentAssertions;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;
using Microsoft.AspNetCore.Authorization;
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

    // Renaming «Student» to «Administrator» made an administrator of everyone who had signed up.
    [Fact]
    public async Task UpdateRole_WithoutSigningIn_IsRefusedAndMakesNobodyAnAdministrator()
    {
        await _server.PostAsync("account/sign-up", NewUser(role: null));

        var first = await RenameRoleAsync(AppRole.Administrator, "Former");
        var second = await RenameRoleAsync(AppRole.Student, AppRole.Administrator);

        var token = await _server.SignInAsync(_userName, _password);
        var other = AccountServer.NewUserName();
        var create = await _server.PostAsync("account/create-user-by-role", new { username = other, email = $"{other}@example.test", password = _password, role = AppRole.Teacher }, token);

        new[] { first.StatusCode, second.StatusCode, create.StatusCode }.Should().Equal(HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
    }

    [Fact]
    public void RoleAddresses_AllOfThem_AreOnlyForAdministrators()
    {
        var addresses = _server.Addresses.Where(address => address.RoutePattern.RawText!.TrimStart('/').StartsWith("app-role/", StringComparison.OrdinalIgnoreCase))
                                         .ToArray();

        addresses.Should().NotBeEmpty();
        addresses.Should().OnlyContain(address => address.Metadata.GetMetadata<IAllowAnonymous>() == null);
        addresses.Should().OnlyContain(address => address.Metadata.GetOrderedMetadata<IAuthorizeData>().Any(rule => rule.Roles == AppRole.Administrator));
    }

    [Fact]
    public async Task UpdateRole_ByStudent_IsForbidden()
    {
        await _server.PostAsync("account/sign-up", NewUser(role: null));
        var token = await _server.SignInAsync(_userName, _password);

        var response = await RenameRoleAsync(AppRole.Student, "Former", token);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateRole_ByAdministrator_IsAllowed()
    {
        var token = await _server.SignInAsync(AccountServer.AdministratorName, AccountServer.AdministratorPassword);

        var response = await RenameRoleAsync(AppRole.Guest, AppRole.Guest, token);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task<HttpResponseMessage> RenameRoleAsync(string role, string newName, string? token = null)
        => await _server.PutAsync("app-role/update", new { id = await _server.FindRoleIdAsync(role), name = newName, normalizedName = newName.ToUpperInvariant() }, token);

    private object NewUser(string? role)
        => role is null
         ? new { username = _userName, email = $"{_userName}@example.test", password = _password }
         : new { username = _userName, email = $"{_userName}@example.test", password = _password, role };
}
