using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Shyryi.WebApi.Client.Impl.Readers;

// Rebuilds the server-side Outres type from the HTTP status, mirroring DefaultOutresActionResultProvider.FromOutres.
internal static class OutresFactory
{
    public static IRunOutcome CreateOutcome(HttpStatusCode status, string message, List<ValidationResult> validationResults)
    {
        if (IsSuccess(status)) return new SuccessOutres(message);

        return status switch
        {
            HttpStatusCode.NotFound => new NotFoundOutres(message),
            HttpStatusCode.UnprocessableEntity => new InvalidOutres(message) { ValidationResults = validationResults },
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => new UnauthorizedOutres(message),
            _ when (int)status >= 500 => new ErrorOutres(message),
            _ => new FailureOutres(message),
        };
    }

    public static IRunResult<TValue> CreateResult<TValue>(HttpStatusCode status, TValue value, string message, List<ValidationResult> validationResults)
    {
        if (IsSuccess(status)) return new SuccessOutres<TValue>(value, message);

        return status switch
        {
            HttpStatusCode.NotFound => new NotFoundOutres<TValue>(value, message),
            HttpStatusCode.UnprocessableEntity => new InvalidOutres<TValue>(value, message) { ValidationResults = validationResults },
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => new UnauthorizedOutres<TValue>(value, message),
            _ when (int)status >= 500 => new ErrorOutres<TValue>(value, message),
            _ => new FailureOutres<TValue>(value, message),
        };
    }

    private static bool IsSuccess(HttpStatusCode status) => (int)status is >= 200 and < 300;
}
