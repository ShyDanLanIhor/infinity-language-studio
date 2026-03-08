using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public class RunResult<TValue> :
    RunOutcome,
    IRunResult<TValue>
{
    public TValue Value { get; set; } = default!;
}
