using Shyryi.Essentials.OutcomeResult.Enums;

namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunOutcome
{
    public OutcomeState State { get; }

    public string Message { get; }
}
