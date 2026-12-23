using Microsoft.AspNetCore.Authorization;

namespace Shyryi.WebApi.Base.AspNetCore.Entities.Access;

// Who may call an endpoint. Every endpoint gets exactly one rule, so rules never combine.
public sealed class WebApiAccess
{
    private enum AccessKind
    {
        Anonymous,
        Authenticated,
        Roles,
    }

    private readonly AccessKind _kind;
    private readonly string[] _roles;

    private WebApiAccess(AccessKind kind, string[] roles)
    {
        _kind = kind;
        _roles = roles;
    }

    public static WebApiAccess Anonymous { get; } = new(AccessKind.Anonymous, []);

    public static WebApiAccess Authenticated { get; } = new(AccessKind.Authenticated, []);

    // Any one of the roles is enough.
    public static WebApiAccess Roles(params string[] roles)
    {
        if (roles.Length == 0 || roles.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("At least one role is required, and role names cannot be empty.", nameof(roles));
        }

        return new(AccessKind.Roles, roles.ToArray());
    }

    internal void ApplyTo(IEndpointConventionBuilder endpoint)
    {
        switch (_kind)
        {
            case AccessKind.Anonymous:
                endpoint.AllowAnonymous();
                break;
            case AccessKind.Authenticated:
                endpoint.RequireAuthorization();
                break;
            case AccessKind.Roles:
                endpoint.RequireAuthorization(new AuthorizeAttribute { Roles = string.Join(',', _roles) });
                break;
        }
    }

    public override string ToString()
        => _kind == AccessKind.Roles ? $"{AccessKind.Roles}({string.Join(", ", _roles)})" : _kind.ToString();
}
