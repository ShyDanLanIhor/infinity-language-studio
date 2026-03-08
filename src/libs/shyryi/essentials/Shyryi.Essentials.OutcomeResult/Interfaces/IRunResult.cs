namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunResult<TValue> :
    IRunOutcome
{
    public TValue Value { get; }
}
