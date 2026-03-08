using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shyryi.Essentials.Utils;

public static partial class EnumerableUtil
{
    public static ReadOnlySpan<TSource> ToReadOnlySpanOrEmpty<TSource>(this IEnumerable<TSource> enumerable)
    {
        if (enumerable.GetType() == typeof(TSource[]))
        {
            return (ReadOnlySpan<TSource>)Unsafe.As<TSource[]>((object)enumerable);
        }
        else if (enumerable.GetType() == typeof(List<TSource>))
        {
            return (ReadOnlySpan<TSource>)CollectionsMarshal.AsSpan<TSource>(Unsafe.As<List<TSource>>((object)enumerable));
        }

        return ReadOnlySpan<TSource>.Empty;
    }

    internal static bool TryGetReadOnlySpan<TSource>(this IEnumerable<TSource> enumerable, out ReadOnlySpan<TSource> span)
    {
        var gotSpan = true;

        if (enumerable.GetType() == typeof(TSource[]))
        {
            span = (ReadOnlySpan<TSource>)Unsafe.As<TSource[]>((object)enumerable);
        }
        else if (enumerable.GetType() == typeof(List<TSource>))
        {
            span = (ReadOnlySpan<TSource>)CollectionsMarshal.AsSpan<TSource>(Unsafe.As<List<TSource>>((object)enumerable));
        }
        else
        {
            span = ReadOnlySpan<TSource>.Empty;
            gotSpan = false;
        }

        return gotSpan;
    }
}
