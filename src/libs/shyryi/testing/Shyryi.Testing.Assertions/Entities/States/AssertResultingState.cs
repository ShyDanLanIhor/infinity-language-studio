namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct AssertResultingState<TSource>
{
    internal AssertionState<TSource> AssertionState { get; }
    internal string? Message { get; }

    internal AssertResultingState(AssertionState<TSource> state, string? message)
    {
        AssertionState = state;
        Message = message;
    }

    public OtherwiseState<TSource> Otherwise() => new OtherwiseState<TSource>(this);
}
