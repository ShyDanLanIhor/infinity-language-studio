using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Data;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Controllers;
using InfinityLanguageStudio.Service.WebApi.AspCore.Endpoints;
using InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shyryi.WebApi.Base.AspNetCore.Utils;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;

// The server as Program.cs puts it together: addresses, handlers, Identity, tokens and EF with its proxies. Only the database lies in memory.
public sealed class IlsServer :
    IAsyncLifetime
{
    private const string Issuer = "https://server.test";

    private const string Audience = "https://client.test";

    public const string AdministratorName = "administrator";

    public static readonly string AdministratorPassword = NewPassword();

    private static readonly string JwtKey = NewPassword();

    private WebApplication _app = null!;

    public IEnumerable<RouteEndpoint> Addresses => ((IEndpointRouteBuilder)_app).DataSources.SelectMany(source => source.Endpoints).OfType<RouteEndpoint>();

    // The server reads these from the environment, which all tests of the process share, so they are set once.
    static IlsServer()
    {
        Environment.SetEnvironmentVariable(HostConfig.Environment.Variable.WebApiAdmin.UserName.EnvVarName, AdministratorName);
        Environment.SetEnvironmentVariable(HostConfig.Environment.Variable.WebApiAdmin.Password.EnvVarName, AdministratorPassword);
        Environment.SetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Key.EnvVarName, JwtKey);
        Environment.SetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Issuer.EnvVarName, Issuer);
        Environment.SetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Audience.EnvVarName, Audience);
    }

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();

        builder.Services.AddDbContext<IlsDbContext>(options => options.UseInMemoryDatabase(nameof(IlsServer)).UseLazyLoadingProxies());

        builder.Services.AddIdentity<AppUser, AppRole>(options => options.User.RequireUniqueEmail = true)
                        .AddEntityFrameworkStores<IlsDbContext>()
                        .AddDefaultTokenProviders();

        builder.Services.AddAuthentication(options =>
                        {
                            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                        })
                        .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
                        {
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey)),
                            ValidIssuer = Issuer,
                            ValidAudience = Audience,
                        });

        builder.Services.AddOutresActionResultProvider();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IIlsDbDataContext, IlsDbDataContext>();
        builder.Services.AddIlsHandlers();
        builder.Services.AddHttpContextCurrentUser();
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
        builder.Services.AddControllers()
                        .AddApplicationPart(typeof(AccountController).Assembly)
                        .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

        _app = builder.Build();
        _app.UseAuthentication();
        _app.UseAuthorization();
        _app.MapControllers();
        _app.MapIlsWebApi();

        using (var scope = _app.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<IlsDbContext>().Database.EnsureCreatedAsync();
        }

        await _app.StartAsync();
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    public static string NewPassword() => $"{Convert.ToHexString(RandomNumberGenerator.GetBytes(24))}aA1!";

    public static string NewUserName() => $"user{Guid.NewGuid():N}";

    public async Task<HttpResponseMessage> PostAsync(string address, object data, string? token = null)
    {
        using var client = CreateClient(token);

        return await client.PostAsJsonAsync(address, new { data });
    }

    public async Task<HttpResponseMessage> PutAsync(string address, object data, string? token = null)
    {
        using var client = CreateClient(token);

        return await client.PutAsJsonAsync(address, new { data });
    }

    public async Task<HttpResponseMessage> GetAsync(string address, string? token = null)
    {
        using var client = CreateClient(token);

        return await client.GetAsync(address);
    }

    public async Task<HttpResponseMessage> RetrieveByIdAsync(string service, Guid id, string? token = null)
    {
        using var client = CreateClient(token);

        return await client.PostAsJsonAsync($"{service}/retrieve-by-id", new { id });
    }

    public async Task AddToDatabaseAsync(params object[] entities)
    {
        using var scope = _app.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IlsDbContext>();

        database.AddRange(entities);
        await database.SaveChangesAsync();
    }

    public async Task<string> SignInAsync(string userName, string password)
    {
        var response = await PostAsync("account/sign-in", new { username = userName, password });
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        return json.RootElement.GetProperty("value").GetString()!;
    }

    public async Task<IList<string>?> FindRolesAsync(string userName)
    {
        using var scope = _app.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        return await users.FindByNameAsync(userName) is { } user ? await users.GetRolesAsync(user) : null;
    }

    public async Task<Guid> FindRoleIdAsync(string role)
    {
        using var scope = _app.Services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

        return (await roles.FindByNameAsync(role))!.Id;
    }

    private HttpClient CreateClient(string? token)
    {
        var client = _app.GetTestClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(JwtBearerDefaults.AuthenticationScheme, token);

        return client;
    }
}
