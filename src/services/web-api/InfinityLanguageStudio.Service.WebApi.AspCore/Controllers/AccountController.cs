using InfinityLanguageStudio.Host.Shared;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Bases;
using InfinityLanguageStudio.Service.WebApi.AspCore.Models;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Utils;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using System.Security.Claims;
using System.Web;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers;

[Route("[controller]")]
[ApiController]
public partial class AccountController :
    AccountControllerBase
{
    protected readonly IEmailService EmailService;
    protected readonly IInjectionService<AppUser, AppUserDto> AppUserInjectionService;

    public AccountController(IOutresActionResultProvider outres, UserManager<AppUser> userManager,
                                                                 SignInManager<AppUser> signInManager,
                                                                 RoleManager<AppRole> roleManager,
                                                                 IEmailService emailService,
                                                                 IInjectionService<AppUser, AppUserDto> appUserInjectionService) :
        base(outres, userManager, signInManager, roleManager)
    {
        EmailService = emailService;
        AppUserInjectionService = appUserInjectionService;
    }

    private static string AngularClientUrl
    {
        get
        {
            var url = Environment.GetEnvironmentVariable(HostConfig.Environment.Variable.Resource.Client.Angular.Url.EnvVarName);
            if (url is null) throw new ArgumentNullException(nameof(url), "Angular client URL is not defined in environment variables");

            return url;
        }
    }

    [HttpPost("forgot-password")]
    public async Task<ActionResult<IRunOutcome>> ForgotPassword([FromBody] DataRequest<ForgotPasswordModel> request)
    {
        var data = request.Data;

        var userResult = await GetUserByEmailInternalAsync(data.Email);
        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var user = userResult.Value;

        if (user.EmailConfirmed is false)
        {
            return Outres.BadRequest("User email is not confirmed");
        }

        var token = await UserManager.GeneratePasswordResetTokenAsync(user);

        var encodedUserId = HttpUtility.UrlEncode(user.Id.ToString());
        var encodedToken = HttpUtility.UrlEncode(token);

        var resetLink = $"{AngularClientUrl}/reset-password?userId={encodedUserId}&token={encodedToken}";

        await EmailService.SendAsync(new(new()
        {
            Subject = "Password Reset",
            Body = $"""
                   <html>
                      <body style='font-family: Arial, sans-serif;'>
                          <div style='background-color: #f0f0f0; padding: 20px;'>
                              <h1 style='color: #0070c0;'>Infinity Studio Password Reset</h1>
                              <p>Hi {user.UserName}!</p>
                              <p>To reset your password, follow the <a href='{resetLink}'>link</a>.</p>
                              <p>Please, don't share any of your private information.</p>
                              <p style='color: #FF0000;'>If you didn't send a message about password recovery, don't click on the link.</p>
                          </div>
                      </body>
                   </html>
                   """,
            Recipients = [user.Email!],
        }));

        return Outres.Ok("Password reset link was send to email");
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<IRunOutcome>> ResetPassword([FromBody] DataRequest<ResetPasswordModel> request)
    {
        var data = request.Data;

        var userResult = await GetUserByIdInternalAsync(data.UserId);
        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var result = await UserManager.ResetPasswordAsync(userResult.Value, data.Token, data.Password);
        if (!result.Succeeded)
        {
            return Outres.BadRequest("Could not reset password");
        }

        return Outres.Ok("Password is resetted");
    }

    [HttpPost("confirm-email")]
    public async Task<ActionResult<IRunOutcome>> ConfirmEmail([FromBody] DataRequest<ConfirmEmailModel> request)
    {
        var data = request.Data;

        var userResult = await GetUserByEmailInternalAsync(data.Email);
        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var user = userResult.Value;

        if (user.EmailConfirmed)
        {
            return Outres.BadRequest("Email is already confirmed");
        }

        var result = await UserManager.ConfirmEmailAsync(userResult.Value, data.Token);
        if (!result.Succeeded)
        {
            return Outres.BadRequest("Could not confirm email");
        }

        return Outres.Ok("Email is confirmed");
    }

    [HttpPost("send-email-confirmation")]
    public async Task<ActionResult<IRunOutcome>> SendEmailConfirmation([FromBody] DataRequest<SendEmailConfirmationModel> request)
    {
        var data = request.Data;

        var userResult = await GetUserByIdInternalAsync(data.UserId);
        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var user = userResult.Value;

        if (user.Email is null)
        {
            return Outres.BadRequest("Email is not defined");
        }

        if (user.EmailConfirmed)
        {
            return Outres.BadRequest("Email is already confirmed");
        }

        var token = await UserManager.GenerateEmailConfirmationTokenAsync(user);

        var encodedEmail = HttpUtility.UrlEncode(user.Email);
        var encodedToken = HttpUtility.UrlEncode(token);

        var confirmLink = $"{AngularClientUrl}/confirm-email?email={encodedEmail}&token={encodedToken}";

        var emailResult = await EmailService.SendAsync(new(new()
        {
            Subject = "Email Confirmation",
            Body = $"""
                   <html>
                       <body style='font-family: Arial, sans-serif;'>
                           <div style='background-color: #f0f0f0; padding: 20px;'>
                               <h1 style='color: #0070c0;'>Infinity Studio Email Confirmation</h1>
                               <p>Hi {user.UserName}!</p>
                               <p>To confirm your email, follow the <a href='{confirmLink}'>link</a>.</p>
                               <p>Please, don't share any of your private information.</p>
                           </div>
                       </body>
                   </html>
                   """,
            Recipients = [user.Email],
        }));

        return Outres.FromOutres(emailResult);
    }

    [HttpPost("sign-up")]
    public async Task<ActionResult<IRunOutcome>> SignUp([FromBody] DataRequest<SignUpModel> request)
    {
        var data = request.Data;

        var user = new AppUser
        {
            UserName = data.Username,
            Email = data.Email,
        };

        // Whoever signs up is a student. Any other role is given by an administrator, never asked for in the request.
        var registerResult = await RegisterInternalAsync(user, data.Password, AppRole.Student);

        return Outres.FromOutres(registerResult);
    }

    [HttpPost("create-user-by-role")]
    [Authorize(Roles = AppRole.Administrator)]
    public async Task<ActionResult<IRunOutcome>> CreateUserByRole([FromBody] DataRequest<CreateUserByRoleModel> request)
    {
        var data = request.Data;

        // Asked before the user is created, otherwise a user without any role would be left behind.
        var roleExistsResult = await RoleExistsInternalAsync(data.Role);
        if (roleExistsResult.Value is false)
        {
            return Outres.BadRequest("Role does not exist");
        }

        var user = new AppUser
        {
            UserName = data.Username,
            Email = data.Email,
        };

        var registerResult = await RegisterInternalAsync(user, data.Password, data.Role);

        return Outres.FromOutres(registerResult);
    }

    [HttpPost("sign-in")]
    public async Task<ActionResult<IRunOutcome>> SignIn([FromBody] DataRequest<SignInModel> request)
    {
        var data = request.Data;

        var userResult = await GetUserByNameInternalAsync(data.Username);
        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var user = userResult.Value;

        var loginResult = await LoginInternalAsync(user, data.Password);
        if (loginResult.IsFailed())
        {
            return Outres.FromOutres(loginResult);
        }

        var httpUserResult = GenerateCurrentUserByHttpContext();
        if (httpUserResult.IsFailed())
        {
            return Outres.FromOutres(httpUserResult);
        }

        var tokenResult = GenerateJwtToken(httpUserResult.Value);

        return Outres.FromOutres(tokenResult);
    }

    [HttpPost("sign-out")]
    public async Task<ActionResult<IRunOutcome>> LogOut()
    {
        var result = await LogOutInternalAsync();

        return Outres.FromOutres(result);
    }

    [HttpGet("get-current-app-user")]
    public async Task<ActionResult<IRunResult<AppUserDto>>> GetCurrentAppUser()
    {
        if (User.Identity is null)
        {
            return Outres.BadRequest("Could not get user identity");
        }

        if (!User.Identity.IsAuthenticated)
        {
            return Outres.BadRequest("User is not authenticated");
        }

        if (User.Identity.Name is null)
        {
            return Outres.BadRequest("Could not get user name");
        }

        var userResult = await GetUserByNameInternalAsync(User.Identity.Name);

        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        // Same mapping as the app-user endpoints (roles included); the Identity entity itself must never reach the client.
        var user = await AppUserInjectionService.ToDtoAsync(userResult.Value);

        return Outres.Ok(user);
    }

    [HttpGet("get-current-app-user-token")]
    public ActionResult<IRunResult<string>> GetCurrentAppUserToken()
    {
        if (User.Identity is null)
        {
            return Outres.BadRequest("Could not get user identity");
        }

        if (!User.Identity.IsAuthenticated)
        {
            return Outres.BadRequest("User is not authenticated");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return Outres.BadRequest("Could not get user id");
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

        var tokenResult = GenerateJwtToken(user);

        return Outres.FromOutres(tokenResult);
    }

    [HttpPost("delete-user")]
    public async Task<ActionResult<IRunOutcome>> DeleteUser([FromBody] IdRequest<string> request)
    {
        var id = request.Id;

        var userResult = await GetUserByIdInternalAsync(id.ToString());

        if (userResult.IsFailed())
        {
            return Outres.FromOutres(userResult);
        }

        var user = userResult.Value;

        var deleteResult = await UserManager.DeleteAsync(user);

        if (!deleteResult.Succeeded)
        {
            return Outres.BadRequest("Could not delete user");
        }

        return Outres.Ok("User deleted successfully");
    }
}
