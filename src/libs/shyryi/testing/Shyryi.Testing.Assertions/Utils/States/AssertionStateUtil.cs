using Shyryi.Testing.Assertions.Entities.States;
using Shyryi.Testing.Assertions.Interfaces.States;
using System.Runtime.CompilerServices;

namespace Shyryi.Testing.Assertions.Utils.States;

public static class AssertionStateUtil
{
    public static AssertionState<TSource> Assert<TSource>(this TSource value, [CallerArgumentExpression("value")] string? name = null)
        => new AssertionState<TSource>(value);

    public static string GetName<TSource>(this IAssertionState<TSource> state)
        => state.Name ?? typeof(TSource).Name;
}
