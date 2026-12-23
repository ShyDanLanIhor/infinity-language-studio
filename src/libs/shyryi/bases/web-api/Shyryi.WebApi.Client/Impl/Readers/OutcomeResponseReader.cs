using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Client.Entities.Payloads;
using Shyryi.WebApi.Client.Interfaces;
using System.Text.Json;

namespace Shyryi.WebApi.Client.Impl.Readers;

internal sealed class OutcomeResponseReader :
    IWebApiResponseReader<IRunOutcome>
{
    public static OutcomeResponseReader Instance { get; } = new();

    public async Task<IRunOutcome> ReadAsync(HttpResponseMessage response, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken)
    {
        var (payload, text) = await WebApiResponseParser.ReadPayloadAsync<OutresPayload>(response, jsonSerializerOptions, cancellationToken).ConfigureAwait(false);

        var message = WebApiResponseParser.GetMessage(response, payload, text);
        var validationResults = WebApiResponseParser.GetValidationResults(payload);

        return OutresFactory.CreateOutcome(response.StatusCode, message, validationResults);
    }

    public IRunOutcome CreateTransportFailure(string message) => new FailureOutres(message);
}
