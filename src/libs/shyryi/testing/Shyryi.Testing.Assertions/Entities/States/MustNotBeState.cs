using Shyryi.Testing.Assertions.Resources;
using Shyryi.Testing.Assertions.Utils.States;
using System.Text.Json;

namespace Shyryi.Testing.Assertions.Entities.States;

public readonly struct MustNotBeState<TSource>
{
    internal AssertionState<TSource> AssertionState { get; }

    internal MustNotBeState(AssertionState<TSource> state)
    {
        AssertionState = state;
    }

    public AssertResultingState<TSource> OfType<TTarget>()
    {
        var message = AssertionState.Value is TTarget
                    ? string.Format(AssertionMessages.SourceMustNotBeOfTypeTarget, AssertionState.GetName(), typeof(TTarget).FullName)
                    : null;

        return new AssertResultingState<TSource>(AssertionState, message);
    }

    public AssertResultingState<TSource> ExactType<TTarget>() => ExactType(typeof(TTarget));

    public AssertResultingState<TSource> ExactType(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));

        var message = typeof(TSource) == type
                    ? string.Format(AssertionMessages.SourceMustNotBeExactTypeTarget, AssertionState.GetName(), type.FullName)
                    : null;

        return new AssertResultingState<TSource>(AssertionState, message);
    }

    public AssertResultingState<TSource> AssignableFrom<TTarget>() => AssignableFrom(typeof(TTarget));

    public AssertResultingState<TSource> AssignableFrom(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));

        var message = typeof(TSource).IsAssignableFrom(type)
                    ? string.Format(AssertionMessages.SourceMustNotBeAssignableFromTypeTarget, AssertionState.GetName(), type.FullName)
                    : null;

        return new AssertResultingState<TSource>(AssertionState, message);
    }

    public AssertResultingState<TSource> AssignableTo<TTarget>() => AssignableTo(typeof(TTarget));

    public AssertResultingState<TSource> AssignableTo(Type type)
    {
        if (type is null) throw new ArgumentNullException(nameof(type));

        var message = typeof(TSource).IsAssignableTo(type)
                    ? string.Format(AssertionMessages.SourceMustNotBeAssignableToTypeTarget, AssertionState.GetName(), type.FullName)
                    : null;

        return new AssertResultingState<TSource>(AssertionState, message);
    }

    public AssertResultingState<TSource> EqualTo<TTarget>(TTarget target)
    {
        var json = JsonSerializer.SerializeToElement(target);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = AssertionState.Equals(target)
                    ? string.Format(AssertionMessages.SourceMustNotBeEqualToTarget, AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(AssertionState, message);
    }
}
