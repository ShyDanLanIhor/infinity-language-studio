using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public class CausedRunResult<TCause, TValue> :
    RunResult<TValue>,
    IRunCausedResult<TCause, TValue>
    where TCause : Enum
{
    public TCause Cause { get; set; } = default!;
}
