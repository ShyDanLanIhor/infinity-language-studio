using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Utils;

public static class OutcomeResultUtil
{
    internal static bool IsSuccessedInternal(this IRunOutcome outcome) => outcome.State is OutcomeState.Success;

    internal static bool IsFailedInternal(this IRunOutcome outcome) => outcome.State is OutcomeState.Failure;
}
