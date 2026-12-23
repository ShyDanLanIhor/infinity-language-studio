namespace Shyryi.WebApi.Client.Attributes;

// Generates into the marked static partial class, at compile time (so it works under AOT):
// - a client per IWebApiService contract, which sends each request through ISender;
// - Add{ClassName}(IServiceCollection), registering the clients as the contracts;
// - Map{ClassName}(WebApiSenderOptions), mapping every request to the endpoint the server maps for it.
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class WebApiClientsAttribute :
    Attribute
{
    public WebApiClientsAttribute(params Type[] contracts)
    {
        Contracts = contracts;
    }

    public Type[] Contracts { get; }
}
