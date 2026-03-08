using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public class RunOutcome :
    IRunOutcome
{
    public OutcomeState State { get; set; }

    public string Message { get; set; } = string.Empty;
}
