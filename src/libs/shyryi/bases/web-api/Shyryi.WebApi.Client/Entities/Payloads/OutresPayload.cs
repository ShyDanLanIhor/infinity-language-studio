using Shyryi.Essentials.OutcomeResult.Enums;

namespace Shyryi.WebApi.Client.Entities.Payloads;

// Wire shape of an Outres response merged with ASP.NET ProblemDetails, so any error body is read in one pass.
// Public, so an AOT app can list the closed types in its own source-generated JsonSerializerContext.
public class OutresPayload
{
    public OutcomeState State { get; set; }

    public string? Message { get; set; }

    public List<ValidationResultPayload>? ValidationResults { get; set; }

    public string? Title { get; set; }

    public Dictionary<string, string[]>? Errors { get; set; }
}

public sealed class OutresPayload<TValue> :
    OutresPayload
{
    public TValue? Value { get; set; }
}

public sealed class ValidationResultPayload
{
    public string? ErrorMessage { get; set; }

    public List<string>? MemberNames { get; set; }
}
