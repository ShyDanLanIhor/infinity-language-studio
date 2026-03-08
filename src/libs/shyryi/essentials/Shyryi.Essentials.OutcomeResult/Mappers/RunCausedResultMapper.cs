using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Mappers;

public static class RunCausedResultMapper
{
    public static IRunCausedResult<TCause, TValue> AsRunCausedResult<TCause, TValue>(this IRunCausedResult<TCause, TValue> result)
        where TCause : Enum
        => result;

    public static IRunResult<TValue> AsRunResult<TCause, TValue>(this IRunCausedResult<TCause, TValue> result)
        where TCause : Enum
        => result;

    public static IRunCausedOutcome<TCause> AsRunCausedOutcome<TCause, TValue>(this IRunCausedResult<TCause, TValue> result)
        where TCause : Enum
        => result;

    public static IRunOutcome AsRunOutcome<TCause, TValue>(this IRunCausedResult<TCause, TValue> result)
        where TCause : Enum
        => result;
}
