using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Client.Impl;
using Shyryi.WebApi.Client.Impl.Readers;
using Shyryi.WebApi.Client.Interfaces;
using System.Text.Json;

namespace Shyryi.WebApi.Client.Entities.Options;

// Contract endpoints are mapped by the code [WebApiClients] generates; the Map* methods also map requests by hand.
public class WebApiSenderOptions
{
    private readonly Dictionary<Type, IWebApiEndpoint> _endpoints = new();

    public Uri? BaseAddress { get; set; }

    // Web defaults match ASP.NET Core (camelCase, case-insensitive reading). Set TypeInfoResolver for trimmed/AOT apps.
    public JsonSerializerOptions JsonSerializerOptions { get; set; } = new(JsonSerializerDefaults.Web);

    internal IReadOnlyDictionary<Type, IWebApiEndpoint> Endpoints => _endpoints;

    // The request record is the JSON body, except for GET, whose requests have no members.
    public WebApiSenderOptions MapResult<TRequest, TValue>(HttpMethod method, string route)
        where TRequest : IRequest<IRunResult<TValue>>
        => Add(new WebApiEndpoint<TRequest, TRequest, IRunResult<TValue>>(method, route, RequestAsBody<TRequest>(method), ResultResponseReader<TValue>.Instance));

    // For servers that expect a body of another shape than the request.
    public WebApiSenderOptions MapResult<TRequest, TValue, TBody>(HttpMethod method, string route, Func<TRequest, TBody> createBody)
        where TRequest : IRequest<IRunResult<TValue>>
        => Add(new WebApiEndpoint<TRequest, TBody, IRunResult<TValue>>(method, route, createBody, ResultResponseReader<TValue>.Instance));

    // The request record is the JSON body, except for GET, whose requests have no members.
    public WebApiSenderOptions MapOutcome<TRequest>(HttpMethod method, string route)
        where TRequest : IRequest<IRunOutcome>
        => Add(new WebApiEndpoint<TRequest, TRequest, IRunOutcome>(method, route, RequestAsBody<TRequest>(method), OutcomeResponseReader.Instance));

    // For servers that expect a body of another shape than the request.
    public WebApiSenderOptions MapOutcome<TRequest, TBody>(HttpMethod method, string route, Func<TRequest, TBody> createBody)
        where TRequest : IRequest<IRunOutcome>
        => Add(new WebApiEndpoint<TRequest, TBody, IRunOutcome>(method, route, createBody, OutcomeResponseReader.Instance));

    private static Func<TRequest, TRequest>? RequestAsBody<TRequest>(HttpMethod method)
        => method == HttpMethod.Get ? null : static request => request;

    private WebApiSenderOptions Add(IWebApiEndpoint endpoint)
    {
        if (!_endpoints.TryAdd(endpoint.RequestType, endpoint))
        {
            throw new InvalidOperationException($"Request '{endpoint.RequestType}' is already mapped to a Web API endpoint.");
        }

        return this;
    }
}
