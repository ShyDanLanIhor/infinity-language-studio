using Shyryi.Testing.Assertions.Entities.States;
using Shyryi.Testing.Assertions.Resources;
using System.Numerics;
using System.Text.Json;

namespace Shyryi.Testing.Assertions.Utils.States;

public static class MustBeStateUtil
{
    public static AssertResultingState<TSource> SameAs<TSource>(this MustBeState<TSource> source, TSource targetValue)
        where TSource : IEqualityOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = !(source.AssertionState.Value == targetValue)
                    ? string.Format(AssertionMessages.SourceMustBeSameAsTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> GreaterThan<TSource>(this MustBeState<TSource> source, TSource targetValue)
        where TSource : IComparisonOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = !(source.AssertionState.Value > targetValue)
                    ? string.Format(AssertionMessages.SourceMustBeGreaterThanTarget, source.AssertionState.GetName(), targetStr)
                    : null;
        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> LessThan<TSource>(this MustBeState<TSource> source, TSource targetValue)
        where TSource : IComparisonOperators<TSource, TSource, bool>
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = !(source.AssertionState.Value < targetValue)
                    ? string.Format(AssertionMessages.SourceMustBeLessThanTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }

    public static AssertResultingState<TSource> WithReference<TSource>(this MustBeState<TSource> source, TSource targetValue)
        where TSource : class
    {
        var json = JsonSerializer.SerializeToElement(targetValue);
        var targetStr = json.ValueKind is JsonValueKind.Object or JsonValueKind.Array
                      ? Environment.NewLine + json.ToString() : json.ToString();

        var message = !ReferenceEquals(source.AssertionState.Value, targetValue)
                    ? string.Format(AssertionMessages.SourceMustBeWithRefTarget, source.AssertionState.GetName(), targetStr)
                    : null;

        return new AssertResultingState<TSource>(source.AssertionState, message);
    }
}
