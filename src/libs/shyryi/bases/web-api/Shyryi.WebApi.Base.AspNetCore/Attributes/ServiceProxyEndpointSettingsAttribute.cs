namespace Shyryi.WebApi.Base.AspNetCore.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public class ServiceProxyEndpointSettingsAttribute :
    Attribute
{
    public string[] ControllerMethods { get; set; } = [];

    public string[] Roles { get; set; } = [];

    public bool AllowAnonymous { get; set; } = false;
}
