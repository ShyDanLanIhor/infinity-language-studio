using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Utils;

namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunOutcome
{
    public OutcomeState State { get; }

    public string Message { get; }

    public bool IsSuccessed() => this.IsSuccessedInternal();

    public bool IsFailed() => this.IsFailedInternal();
}
