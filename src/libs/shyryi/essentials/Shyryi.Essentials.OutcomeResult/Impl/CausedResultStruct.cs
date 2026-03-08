using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public readonly struct CausedResultStruct<TCause, TValue> :
    IRunCausedResult<TCause, TValue>
    where TCause : Enum
{
    public OutcomeState State { get; }

    public string Message { get; }

    public TValue Value { get; }

    public TCause Cause { get; }

    public CausedResultStruct(OutcomeState state, string message, TValue value, TCause cause)
    {
        State = state;
        Message = message;
        Cause = cause;
        Value = value;
    }

    public OutcomeStruct ToOutcomeStruct() => new OutcomeStruct(State, Message);

    public CausedOutcomeStruct<TCause> ToCausedOutcomeStruct() => new CausedOutcomeStruct<TCause>(State, Message, Cause);

    public ResultStruct<TValue> ToOutcomeResultStruct() => new ResultStruct<TValue>(State, Message, Value);

    public static CausedResultStruct<TCause, TValue> Success(TValue value, string? message = null)
        => new CausedResultStruct<TCause, TValue>(OutcomeState.Success, message ?? string.Empty, value, default!);

    public static CausedResultStruct<TCause, TValue> Failure(TCause cause, string? message = null)
        => new CausedResultStruct<TCause, TValue>(OutcomeState.Failure, message ?? string.Empty, default!, cause);
}
