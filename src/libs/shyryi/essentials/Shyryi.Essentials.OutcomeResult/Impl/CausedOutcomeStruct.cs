using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public readonly struct CausedOutcomeStruct<TCause> :
    IRunCausedOutcome<TCause>
    where TCause : Enum
{
    public OutcomeState State { get; }

    public string Message { get; }

    public TCause Cause { get; }

    internal CausedOutcomeStruct(OutcomeState state, string message, TCause cause)
    {
        State = state;
        Message = message;
        Cause = cause;
    }

    public OutcomeStruct ToOutcomeStruct() => new OutcomeStruct(State, Message);

    public static CausedOutcomeStruct<TCause> Success(string? message = null)
        => new CausedOutcomeStruct<TCause>(OutcomeState.Success, message ?? string.Empty, default!);

    public static CausedOutcomeStruct<TCause> Failure(TCause cause, string? message = null)
        => new CausedOutcomeStruct<TCause>(OutcomeState.Failure, message ?? string.Empty, cause);
}
