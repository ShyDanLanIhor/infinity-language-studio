using Shyryi.App.Base.Enums;

namespace Shyryi.App.Base.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class ServiceProxyHttpMethodAttribute :
    Attribute
{
    public required HttpVerb Verb { get; set; }

    // If specified, applies method-level authorization with the provided roles.
    // If set to an empty array, the method is treated as anonymous (no auth required).
    public string[]? Roles { get; set; } = null;

    // Explicitly allow anonymous access to this method (overrides controller-level authorization).
    public bool AllowAnonymous { get; set; } = false;
}
