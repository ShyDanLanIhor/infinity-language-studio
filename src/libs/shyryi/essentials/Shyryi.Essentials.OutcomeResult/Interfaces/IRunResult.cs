using Shyryi.Essentials.OutcomeResult.Utils;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunResult<TValue> :
    IRunOutcome
{
    public TValue Value { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    new bool IsSuccessed() => this.IsSuccessedInternal();

    [MemberNotNullWhen(false, nameof(Value))]
    new bool IsFailed() => this.IsFailedInternal();
}
