namespace Shyryi.App.Base.IServices;

// The caller of the current request, for record-level rules ("only your own lessons") in handlers and repos.
public interface ICurrentUser
{
    public bool IsAuthenticated { get; }

    // The user id claim; null for anonymous callers.
    public string? Id { get; }

    public bool IsInRole(string role);
}
