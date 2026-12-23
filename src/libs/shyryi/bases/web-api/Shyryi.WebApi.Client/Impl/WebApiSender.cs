using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Client.Interfaces;

namespace Shyryi.WebApi.Client.Impl;

// ISender for clients: every request travels to the Web API instead of an in-process handler.
public sealed class WebApiSender :
    ISender
{
    private readonly HttpClient _httpClient;
    private readonly WebApiEndpointMap _endpointMap;

    public WebApiSender(HttpClient httpClient, WebApiEndpointMap endpointMap)
    {
        _httpClient = httpClient;
        _endpointMap = endpointMap;
    }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!_endpointMap.TryGetEndpoint(request.GetType(), out var endpoint) || endpoint is not IWebApiEndpoint<TResponse> typedEndpoint)
        {
            throw new InvalidOperationException($"No Web API endpoint is mapped for request '{request.GetType()}'.");
        }

        return typedEndpoint.SendAsync(_httpClient, request, _endpointMap.JsonSerializerOptions, cancellationToken);
    }
}
