using Shyryi.Testing.Assertions.Entities.States;
using Shyryi.Testing.Assertions.Resources;
using System.Numerics;
using System.Text.Json;

namespace Shyryi.Testing.Assertions.Utils.States;

public static class MustNotBeStateUtil
{
    public static AssertResultingState<TSource> SameAs<TSource>(this MustNotBeState<TSource> source, TSource targetValue)
        where TSource : IEqualityOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = source.AssertionState.Value == targetValue
                    ? string.Format(AssertionMessages.SourceMustNotBeSameAsTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> GreaterThan<TSource>(this MustNotBeState<TSource> source, TSource targetValue)
        where TSource : IComparisonOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = source.AssertionState.Value > targetValue
                    ? string.Format(AssertionMessages.SourceMustNotBeGreaterThanTarget, source.AssertionState.GetName(), targetStr)
                    : null;
        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> LessThan<TSource>(this MustNotBeState<TSource> source, TSource targetValue)
        where TSource : IComparisonOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = source.AssertionState.Value < targetValue
                    ? string.Format(AssertionMessages.SourceMustNotBeLessThanTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> WithReference<TSource>(this MustNotBeState<TSource> source, TSource targetValue)
        where TSource : class
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = ReferenceEquals(source.AssertionState.Value, targetValue)
                    ? string.Format(AssertionMessages.SourceMustNotBeWithRefTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }
}
