using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;

namespace Shyryi.UI.MVVM.Cqrs.Utils;

// Typed conversions that keep the Outres kind (NotFound, Invalid...) without reflection, unlike MapRunResult.
public static class EntityResultUtil
{
    public static IRunResult<TValue> RequireValue<TValue>(this IRunResult<TValue?> result)
        where TValue : class
    {
        if (result.IsFailed()) return result.ToFailure<TValue>();

        return result.Value is { } value
             ? new SuccessOutres<TValue>(value, result.Message)
             : new NotFoundOutres<TValue>(result.Message);
    }

    public static IRunResult<TValue> ToFailure<TValue>(this IRunOutcome outcome) => outcome switch
    {
        NotFoundOutres => new NotFoundOutres<TValue>(outcome.Message),
        InvalidOutres invalid => new InvalidOutres<TValue>(outcome.Message) { ValidationResults = invalid.ValidationResults },
        UnauthorizedOutres => new UnauthorizedOutres<TValue>(outcome.Message),
        ErrorOutres => new ErrorOutres<TValue>(outcome.Message),
        _ => new FailureOutres<TValue>(outcome.Message),
    };
}
