using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Essentials.OutcomeResult.Impl;

public readonly struct OutcomeStruct :
    IRunOutcome
{
    public OutcomeState State { get; }

    public string Message { get; }

    internal OutcomeStruct(OutcomeState state, string message)
    {
        State = state;
        Message = message;
    }

    public static OutcomeStruct Success(string? message = null)
        => new OutcomeStruct(OutcomeState.Success, message ?? string.Empty);

    public static OutcomeStruct Failure(string? message = null)
        => new OutcomeStruct(OutcomeState.Failure, message ?? string.Empty);
}
