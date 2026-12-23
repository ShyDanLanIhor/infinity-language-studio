using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Client.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Shyryi.WebApi.Client.Impl;

internal sealed class WebApiEndpoint<TRequest, TBody, TResponse> :
    IWebApiEndpoint<TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly Func<TRequest, TBody>? _createBody;
    private readonly IWebApiResponseReader<TResponse> _responseReader;

    public WebApiEndpoint(HttpMethod method, string route, Func<TRequest, TBody>? createBody, IWebApiResponseReader<TResponse> responseReader)
    {
        Method = method;
        Route = route;
        _createBody = createBody;
        _responseReader = responseReader;
    }

    public Type RequestType => typeof(TRequest);

    public HttpMethod Method { get; }

    public string Route { get; }

    public Type? BodyType => _createBody is null ? null : typeof(TBody);

    public async Task<TResponse> SendAsync(HttpClient httpClient, IRequest<TResponse> request, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken)
    {
        using var httpRequest = new HttpRequestMessage(Method, Route);

        if (_createBody is not null)
        {
            var body = _createBody((TRequest)request);
            var bodyTypeInfo = (JsonTypeInfo<TBody>)jsonSerializerOptions.GetTypeInfo(typeof(TBody));

            httpRequest.Content = JsonContent.Create(body, bodyTypeInfo);
        }

        try
        {
            using var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);

            return await _responseReader.ReadAsync(httpResponse, jsonSerializerOptions, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return _responseReader.CreateTransportFailure("Operation was cancelled");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // TaskCanceledException without a cancelled token is HttpClient's timeout.
            return _responseReader.CreateTransportFailure(ex.GetBaseException().Message);
        }
    }
}
