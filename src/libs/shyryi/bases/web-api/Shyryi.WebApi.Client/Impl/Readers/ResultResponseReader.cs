using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Client.Entities.Payloads;
using Shyryi.WebApi.Client.Interfaces;
using System.Text.Json;

namespace Shyryi.WebApi.Client.Impl.Readers;

internal sealed class ResultResponseReader<TValue> :
    IWebApiResponseReader<IRunResult<TValue>>
{
    public static ResultResponseReader<TValue> Instance { get; } = new();

    public async Task<IRunResult<TValue>> ReadAsync(HttpResponseMessage response, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken)
    {
        var (payload, text) = await WebApiResponseParser.ReadPayloadAsync<OutresPayload<TValue>>(response, jsonSerializerOptions, cancellationToken).ConfigureAwait(false);

        var message = WebApiResponseParser.GetMessage(response, payload, text);
        var validationResults = WebApiResponseParser.GetValidationResults(payload);

        return OutresFactory.CreateResult(response.StatusCode, payload is null ? default! : payload.Value!, message, validationResults);
    }

    public IRunResult<TValue> CreateTransportFailure(string message) => new FailureOutres<TValue>(message);
}
