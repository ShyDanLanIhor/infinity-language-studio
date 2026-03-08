using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Mappers;

public static class RunOutcomeMapper
{
    public static IRunOutcome AsRunOutcome(this IRunOutcome outcome) => outcome;
}
