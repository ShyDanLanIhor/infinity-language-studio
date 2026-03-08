namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct MustState<TSource>
{
    internal AssertionState<TSource> AssertionState { get; }

    internal MustState(AssertionState<TSource> state)
    {
        AssertionState = state;
    }

    public MustNotState<TSource> Not() => new MustNotState<TSource>(AssertionState);

    public MustBeState<TSource> Be() => new MustBeState<TSource>(AssertionState);
}