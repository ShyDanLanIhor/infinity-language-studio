using Microsoft.AspNetCore.Mvc;

namespace Shyryi.WebApi.Base.AspNetCore.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class ServiceProxyControllerAttribute :
    ApiControllerAttribute
{
    public string[] Roles { get; set; } = [];
}
