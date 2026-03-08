using Shyryi.Testing.Assertions.Exceptions;
using System.Diagnostics;

namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct OtherwiseState<TSource>
{
    internal AssertResultingState<TSource> AssertionState { get; }

    internal OtherwiseState(AssertResultingState<TSource> state)
    {
        AssertionState = state;
    }

    public void Throw(string? message = null)
    {
        if (string.IsNullOrWhiteSpace(AssertionState.Message)) return;

        message ??= AssertionState.Message;

        throw new AssertFailedException(message);
    }

    public void FailDebug(string? message = null)
    {
        if (string.IsNullOrWhiteSpace(AssertionState.Message)) return;

        message ??= AssertionState.Message;

        Debug.Fail(message);
    }
}
