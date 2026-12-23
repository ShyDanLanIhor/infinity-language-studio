using Shyryi.App.Base.IServices;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Tests.Fakes;

public sealed class FakeCurrentUser :
    ICurrentUser
{
    private readonly string[] _roles;

    private FakeCurrentUser(string? id, string[] roles)
    {
        Id = id;
        _roles = roles;
    }

    public static FakeCurrentUser Anonymous { get; } = new(null, []);

    public static FakeCurrentUser WithRoles(Guid id, params string[] roles) => new(id.ToString(), roles);

    public bool IsAuthenticated => Id is not null;

    public string? Id { get; }

    public bool IsInRole(string role) => _roles.Contains(role, StringComparer.Ordinal);
}
