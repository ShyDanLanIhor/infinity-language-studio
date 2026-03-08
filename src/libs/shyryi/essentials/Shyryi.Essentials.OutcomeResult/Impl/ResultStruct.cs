using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public readonly struct ResultStruct<TValue> :
    IRunResult<TValue>
{
    public OutcomeState State { get; }

    public string Message { get; }

    public TValue Value { get; }

    internal ResultStruct(OutcomeState state, string message, TValue value)
    {
        State = state;
        Message = message;
        Value = value;
    }

    public OutcomeStruct ToOutcomeStruct() => new OutcomeStruct(State, Message);

    public static ResultStruct<TValue> Success(TValue value, string? message = null)
        => new ResultStruct<TValue>(OutcomeState.Success, message ?? string.Empty, value);

    public static ResultStruct<TValue> Failure(string? message = null)
        => new ResultStruct<TValue>(OutcomeState.Failure, message ?? string.Empty, default!);
}
