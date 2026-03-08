namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunCausedResult<TCause, TValue> :
    IRunOutcome,
    IRunResult<TValue>,
    IRunCausedOutcome<TCause>
    where TCause : Enum
{

}
