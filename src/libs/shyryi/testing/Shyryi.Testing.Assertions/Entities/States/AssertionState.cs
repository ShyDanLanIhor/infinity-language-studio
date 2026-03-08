using Shyryi.Testing.Assertions.Interfaces.States;

namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct AssertionState<TSource> :
    IAssertionState<TSource>
{
    internal TSource Value { get; }
    internal string? Name { get; }

    TSource IAssertionState<TSource>.Value => Value;

    string? IAssertionState<TSource>.Name => Name;

    internal AssertionState(TSource value, string? name = null)
    {
        Value = value;
        Name = name;
    }

    public MustState<TSource> Must() => new(this);
}
