using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public class CausedRunOutcome<TCause> :
    RunOutcome,
    IRunCausedOutcome<TCause>
    where TCause : Enum
{
    public TCause Cause { get; set; } = default!;
}
