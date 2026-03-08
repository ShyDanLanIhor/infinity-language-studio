namespace Shyryi.Essentials.Utils;

public static partial class EnumerableUtil
{
    public static void ForEach<TSource>(this IEnumerable<TSource> enumerable, Action<TSource> action)
    {
        if (enumerable is null) throw new ArgumentNullException(nameof(enumerable));

        ReadOnlySpan<TSource> span;
        if (enumerable.TryGetReadOnlySpan<TSource>(out span))
        {
            for (int index = 0; index < span.Length; index++)
            {
                action(span[index]);
            }
        }
        else if (enumerable is IList<TSource> list)
        {
            for (int index = 0; index < list.Count; index++)
            {
                action(list[index]);
            }
        }
        else
        {
            foreach (var current in enumerable)
            {
                action(current);
            }
        }
    }

    public static void ForEach<TSource>(this IEnumerable<TSource> enumerable, Action<TSource, int> action)
    {
        if (enumerable is null) throw new ArgumentNullException(nameof(enumerable));

        ReadOnlySpan<TSource> span;
        if (enumerable.TryGetReadOnlySpan<TSource>(out span))
        {
            for (int index = 0; index < span.Length; index++)
            {
                action(span[index], index);
            }
        }
        else if (enumerable is IList<TSource> list)
        {
            for (int index = 0; index < list.Count; index++)
            {
                action(list[index], index);
            }
        }
        else
        {
            var index = 0;
            foreach (var current in enumerable)
            {
                action(current, index);
                index++;
            }
        }
    }
}
