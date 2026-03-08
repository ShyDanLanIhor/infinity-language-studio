using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Mappers;

public static class RunCausedOutcomeMapper
{
    public static IRunCausedOutcome<TCause> AsRunCausedOutcome<TCause>(this IRunCausedOutcome<TCause> outcome)
        where TCause : Enum
        => outcome;

    public static IRunOutcome AsRunOutcome<TCause, TValue>(this IRunCausedOutcome<TCause> outcome)
        where TCause : Enum
        => outcome;
}
