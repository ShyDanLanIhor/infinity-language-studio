using Shyryi.WebApi.Client.Entities.Payloads;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Shyryi.WebApi.Client.Impl.Readers;

internal static class WebApiResponseParser
{
    private const int MaxRawMessageLength = 500;

    public static async Task<(TPayload? Payload, string? Text)> ReadPayloadAsync<TPayload>(HttpResponseMessage response, JsonSerializerOptions jsonSerializerOptions, CancellationToken cancellationToken)
        where TPayload : OutresPayload
    {
        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(text)) return (null, null);

        try
        {
            // JsonTypeInfo keeps this path trimming-safe when the app supplies a source-generated resolver.
            var typeInfo = (JsonTypeInfo<TPayload>)jsonSerializerOptions.GetTypeInfo(typeof(TPayload));

            return (JsonSerializer.Deserialize(text, typeInfo), text);
        }
        catch (JsonException)
        {
            return (null, text);
        }
    }

    public static string GetMessage(HttpResponseMessage response, OutresPayload? payload, string? text)
    {
        if (payload?.Message is { } message) return message;

        if (payload?.Title is { Length: > 0 } title)
        {
            var errors = payload.Errors?.SelectMany(error => error.Value).ToArray();

            return errors is { Length: > 0 } ? $"{title} {string.Join(" ", errors)}" : title;
        }

        if (payload is null && text is { Length: > 0 })
        {
            return text.Length <= MaxRawMessageLength ? text : text[..MaxRawMessageLength];
        }

        return response.ReasonPhrase ?? ((int)response.StatusCode).ToString();
    }

    public static List<ValidationResult> GetValidationResults(OutresPayload? payload)
        => payload?.ValidationResults?.Select(result => new ValidationResult(result.ErrorMessage, result.MemberNames))
                                       .ToList()
        ?? new List<ValidationResult>();
}
