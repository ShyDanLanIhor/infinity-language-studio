using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Essentials.Utils;

public static partial class EnumerableUtil
{
    public static bool IsEmpty<TSource>(this IEnumerable<TSource> enumerable)
    {
        return !enumerable.Any();
    }

    public static bool None<TSource>(this IEnumerable<TSource> enumerable, Func<TSource, bool> predicate)
    {
        return !enumerable.Any(predicate);
    }

    public static bool IsNullOrEmpty<TSource>([NotNullWhen(false)] this IEnumerable<TSource>? enumerable)
    {
        if (enumerable is null)
        {
            return true;
        }

        return enumerable.IsEmpty();
    }

    public static bool NotNullNorEmpty<TSource>([NotNullWhen(true)] this IEnumerable<TSource>? enumerable)
    {
        return !enumerable.IsNullOrEmpty();
    }

    public static bool Excludes<TSource>(this IEnumerable<TSource> enumerable, TSource src)
    {
        return !enumerable.Contains(src);
    }

    public static IEnumerable<TSource> ToNotNull<TSource>(this IEnumerable<TSource?> enumerable)
        where TSource : notnull
    {
        return enumerable.OfType<TSource>();
    }

    public static IEnumerable<TSource> ValueAsEnumerable<TSource>(this TSource src)
    {
        yield return src;
    }
}
