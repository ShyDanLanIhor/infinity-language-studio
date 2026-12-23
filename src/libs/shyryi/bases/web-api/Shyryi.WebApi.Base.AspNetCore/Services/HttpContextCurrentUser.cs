using Shyryi.App.Base.IServices;
using System.Security.Claims;

namespace Shyryi.WebApi.Base.AspNetCore.Services;

public sealed class HttpContextCurrentUser :
    ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? AuthenticatedUser
        => _httpContextAccessor.HttpContext?.User is { Identity.IsAuthenticated: true } user ? user : null;

    public bool IsAuthenticated => AuthenticatedUser is not null;

    public string? Id => AuthenticatedUser?.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool IsInRole(string role) => AuthenticatedUser?.IsInRole(role) == true;
}
