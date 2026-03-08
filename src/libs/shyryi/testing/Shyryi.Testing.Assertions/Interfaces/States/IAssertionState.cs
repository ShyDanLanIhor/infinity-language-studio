namespace Shyryi.Testing.Assertions.Interfaces.States;

public interface IAssertionState<TSource>
{
    internal TSource Value { get; }
    internal string? Name { get; }
}
