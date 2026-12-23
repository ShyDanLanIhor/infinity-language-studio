using Shyryi.Extras.Mediator.Interfaces;
using System.Text.Json;

namespace Shyryi.WebApi.Client.Interfaces;

// Describes how one request type travels over HTTP; exposed for diagnostics and contract tests.
public interface IWebApiEndpoint
{
    public Type RequestType { get; }

    public HttpMethod Method { get; }

    // Relative to HttpClient.BaseAddress, e.g. "lesson/retrieve-by-id".
    public string Route { get; }

    // Type of the JSON body, or null when the request is sent without a body.
    public Type? BodyType { get; }
}

internal interface IWebApiEndpoint<TResponse> :
    IWebApiEndpoint
{
    public Task<TResponse> SendAsync(HttpClient httpClient, IRequest<TResponse> request, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken);
}
