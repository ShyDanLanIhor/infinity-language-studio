using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Service.WebApi.AspCore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Bases;

public class AccountControllerBase :
    OutresControllerBase
{
    private const string _unknownErrorDescription = "Unknown";

    protected readonly UserManager<AppUser> UserManager;
    protected readonly SignInManager<AppUser> SignInManager;
    protected readonly RoleManager<AppRole> RoleManager;

    public AccountControllerBase(IOutresActionResultProvider outres, UserManager<AppUser> userManager,
                                                                     SignInManager<AppUser> signInManager,
                                                                     RoleManager<AppRole> roleManager) :
        base(outres)
    {
        UserManager = userManager;
        SignInManager = signInManager;
        RoleManager = roleManager;
    }

    protected async Task<IRunOutcome> RegisterInternalAsync(AppUser user, string password, string? role = null, bool createNonExistent = false)
    {
        var result = await UserManager.CreateAsync(user, password);
        if (result.Succeeded is false)
        {
            var codes = result.Errors
                              .Select(error => error.Description)
                              .DefaultIfEmpty(_unknownErrorDescription)
                              .Aggregate((current, next) => $"{current.EnsureEndsWith(".")} {next.EnsureEndsWith(".")}");

            return new FailureOutres(codes);
        }

        if (role is not null)
        {
            var roleResult = await AddUserToRoleInternalAsync(user, role, createNonExistent);
            if (roleResult.IsFailed())
            {
                return roleResult;
            }
        }

        return new SuccessOutres();
    }

    protected async Task<IRunOutcome> AddUserToRoleInternalAsync(AppUser user, string role, bool createNonExistent = false)
    {
        if (createNonExistent)
        {
            await EnsureRoleCreatedInternalAsync(role);
        }
        else
        {
            var existsResult = await RoleExistsInternalAsync(role);

            if (existsResult.Value is false)
            {
                return new FailureOutres("Role already does not exist");
            }
        }

        var addToRoleResult = await UserManager.AddToRoleAsync(user, role);
        if (addToRoleResult.Succeeded is false)
        {
            var roleErrors = addToRoleResult.Errors
                                            .Select(error => error.Description)
                                            .DefaultIfEmpty(_unknownErrorDescription)
                                            .Aggregate((current, next) => $"{current.EnsureEndsWith(".")} {next.EnsureEndsWith(".")}");
            return new FailureOutres(roleErrors);
        }

        return new SuccessOutres();
    }

    protected async Task<IRunResult<bool>> IsUserInRoleInternalAsync(AppUser user, string role)
    {
        var isInRole = await UserManager.IsInRoleAsync(user, role);

        return SuccessOutres.WithValue(isInRole);
    }

    protected async Task<IRunResult<bool>> RoleExistsInternalAsync(string role)
    {
        var exists = await RoleManager.RoleExistsAsync(role);

        return SuccessOutres.WithValue(exists);
    }

    protected async Task<IRunOutcome> CreateRoleInternalAsync(string role)
    {
        var existsResult = await RoleExistsInternalAsync(role);

        if (existsResult.IsFailed())
        {
            return existsResult;
        }

        if (existsResult.Value)
        {
            return new FailureOutres("Role already exists");
        }

        var result = await RoleManager.CreateAsync(new AppRole(role));
        if (result.Succeeded is false)
        {
            var roleErrors = result.Errors
                                   .Select(error => error.Description)
                                   .DefaultIfEmpty(_unknownErrorDescription)
                                   .Aggregate((current, next) => $"{current.EnsureEndsWith(".")} {next.EnsureEndsWith(".")}");

            return new FailureOutres(roleErrors);
        }

        return new SuccessOutres();
    }

    protected async Task<IRunOutcome> EnsureRoleCreatedInternalAsync(string role)
    {
        var existsResult = await RoleExistsInternalAsync(role);

        if (existsResult.IsFailed())
        {
            return existsResult;
        }

        if (existsResult.Value)
        {
            return new SuccessOutres("Role already exists");
        }

        var result = await RoleManager.CreateAsync(new AppRole(role));
        if (result.Succeeded is false)
        {
            var roleErrors = result.Errors
                                   .Select(error => error.Description)
                                   .DefaultIfEmpty(_unknownErrorDescription)
                                   .Aggregate((current, next) => $"{current.EnsureEndsWith(".")} {next.EnsureEndsWith(".")}");

            return new FailureOutres(roleErrors);
        }

        return new SuccessOutres();
    }

    protected async Task<IRunResult<AppUser>> GetUserByNameInternalAsync(string username)
    {
        var user = await UserManager.FindByNameAsync(username);
        if (user is null)
        {
            return new NotFoundOutres<AppUser>
            {
                Message = "Could not find user by username",
            };
        }

        return SuccessOutres.WithValue(user);
    }

    protected async Task<IRunResult<AppUser>> GetUserByEmailInternalAsync(string email)
    {
        var user = await UserManager.FindByEmailAsync(email);
        if (user is null)
        {
            return new NotFoundOutres<AppUser>
            {
                Message = "Could not find user by email",
            };
        }

        return SuccessOutres.WithValue(user);
    }

    protected async Task<IRunResult<AppUser>> GetUserByIdInternalAsync(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return new NotFoundOutres<AppUser>
            {
                Message = "Could not find user by id",
            };
        }

        return SuccessOutres.WithValue(user);
    }

    protected async Task<IRunOutcome> LoginInternalAsync(AppUser user, string password, bool isPersistent = false, bool lockoutOnFailure = false)
    {
        var result = await SignInManager.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure);
        if (result.Succeeded is false)
        {
            return new UnauthorizedOutres("Invalid username or password");
        }

        return new SuccessOutres();
    }

    protected async Task<IRunOutcome> LogOutInternalAsync()
    {
        await SignInManager.SignOutAsync();

        return new SuccessOutres();
    }

    protected IRunResult<CurrentUserModel> GenerateCurrentUserByHttpContext()
    {
        if (User.Identity is null)
        {
            return new FailureOutres<CurrentUserModel>
            {
                Message = "Could not get user identity",
            };
        }

        if (!User.Identity.IsAuthenticated)
        {
            return new FailureOutres<CurrentUserModel>
            {
                Message = "User is not authenticated",
            };
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return new FailureOutres<CurrentUserModel>
            {
                Message = "Could not get user id",
            };
        }

        var user = new CurrentUserModel
        {
            Id = userId,
            UserName = User.Identity?.Name,
            Email = User.FindFirstValue(ClaimTypes.Email),
            Roles = User.FindAll(ClaimTypes.Role)
                        .Select(r => r.Value)
                        .ToList()
        };

        return SuccessOutres.WithValue(user);
    }

    protected IRunResult<string> GenerateJwtToken(CurrentUserModel user)
    {
        var jwtKey = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Key.EnvVarName);

        if (jwtKey is null)
        {
            return new FailureOutres<string>
            {
                Message = "JWT key is not configured.",
            };
        }

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        };

        if (user.UserName.NotNullNorWhiteSpace())
        {
            var claim = new Claim(ClaimTypes.Name, user.UserName);
            claims.Add(claim);
        }

        if (user.Email.NotNullNorWhiteSpace())
        {
            var claim = new Claim(ClaimTypes.Email, user.Email);
            claims.Add(claim);
        }

        var roleClaims = user.Roles
                             .Select(role => new Claim(ClaimTypes.Role, role));

        claims.AddRange(roleClaims);

        var token = new JwtSecurityToken(
            Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Issuer.EnvVarName),
            Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Jwt.Audience.EnvVarName),
            claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        var tokenHandler = new JwtSecurityTokenHandler();

        var tokenText = tokenHandler.WriteToken(token);

        return SuccessOutres.WithValue(tokenText);
    }
}
