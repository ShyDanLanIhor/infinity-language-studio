using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static class OutcomeResultUtil
{
    public static bool IsSuccessed(this IRunOutcome outcome) => outcome.State is OutcomeState.Success;

    public static bool IsFailed(this IRunOutcome outcome) => outcome.State is OutcomeState.Failure;
}
