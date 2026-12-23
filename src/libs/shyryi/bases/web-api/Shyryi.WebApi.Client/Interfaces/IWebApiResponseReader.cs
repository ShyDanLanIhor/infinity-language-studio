using System.Text.Json;

namespace Shyryi.WebApi.Client.Interfaces;

internal interface IWebApiResponseReader<TResponse>
{
    public Task<TResponse> ReadAsync(HttpResponseMessage response, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken);

    // Result for failures that never reached the server, e.g. a lost connection.
    public TResponse CreateTransportFailure(string message);
}
