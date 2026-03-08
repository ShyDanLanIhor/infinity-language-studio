namespace Shyryi.Essentials.OutcomeResult.Interfaces;

public interface IRunCausedOutcome<TCause> :
    IRunOutcome
{
    public TCause Cause { get; }
}
