namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct MustNotState<TSource>
{
    internal AssertionState<TSource> AssertionState { get; }

    internal MustNotState(AssertionState<TSource> state)
    {
        AssertionState = state;
    }

    public MustState<TSource> Not() => new MustState<TSource>(AssertionState);

    public MustNotBeState<TSource> Be() => new MustNotBeState<TSource>(AssertionState);
}