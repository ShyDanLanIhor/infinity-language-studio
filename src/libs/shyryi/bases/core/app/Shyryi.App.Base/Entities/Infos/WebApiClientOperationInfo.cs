using System.Reflection;

namespace Shyryi.App.Base.Entities.Infos;

internal class WebApiClientOperationInfo
{
    public string Route { get; set; } = null!;
    public string MethodName { get; set; } = null!;
    public MethodInfo Implementation { get; set; } = null!;
    public Type? ArgumentType { get; set; }
    public Type ResultType { get; set; } = null!;
    public HttpMethod HttpMethod { get; set; } = null!;
}
