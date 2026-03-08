namespace Shyryi.Essentials.Utils;

public static partial class EnumerableUtil
{
    public static TSource? UniqueOrDefault<TSource>(this IEnumerable<TSource> enumerable)
    {
        if (enumerable is null) throw new ArgumentNullException(nameof(enumerable));

        if (enumerable is IList<TSource> list)
        {
            if (list.Count is 1)
            {
                return list[0];
            }

            return default;
        }

        using (IEnumerator<TSource> enumerator = enumerable.GetEnumerator())
        {
            if (!enumerator.MoveNext())
            {
                return default;
            }

            TSource result = enumerator.Current;

            if (!enumerator.MoveNext())
            {
                return result;
            }
        }

        return default;
    }

    private const string _uniqueExceptionMessage = "Sequence contains less or more than one element";
    public static TSource Unique<TSource>(this IEnumerable<TSource> enumerable)
    {
        var source = enumerable.UniqueOrDefault();

        if (source is null)
        {
            throw new InvalidOperationException(_uniqueExceptionMessage);
        }

        return source;
    }

    public static TSource? UniqueOrDefault<TSource>(this IEnumerable<TSource> enumerable, Func<TSource, bool> predicate)
    {
        if (enumerable is null)
        {
            throw new ArgumentNullException(nameof(enumerable));
        }

        if (predicate is null)
        {
            throw new ArgumentNullException(nameof(predicate));
        }

        TSource? unique = default;
        bool foundUnique = false;

        ReadOnlySpan<TSource> span;
        if (enumerable.TryGetReadOnlySpan<TSource>(out span))
        {
            for (int index = 0; index < span.Length; index++)
            {
                TSource current = span[index];

                if (predicate(current))
                {
                    if (foundUnique)
                    {
                        return default;
                    }

                    unique = current;
                    foundUnique = true;
                }
            }
        }
        else if (enumerable is IList<TSource> list)
        {
            for (int index = 0; index < list.Count; index++)
            {
                TSource current = list[index];

                if (predicate(current))
                {
                    if (foundUnique)
                    {
                        return default;
                    }

                    unique = current;
                    foundUnique = true;
                }
            }
        }
        else
        {
            using (IEnumerator<TSource> enumerator = enumerable.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    TSource current = enumerator.Current;

                    if (predicate(current))
                    {
                        if (foundUnique)
                        {
                            return default;
                        }

                        unique = current;
                        foundUnique = true;
                    }
                }
            }
        }

        return unique;
    }

    private const string _uniqueWithPredicateExceptionMessage = "Sequence contains less or more than one specified element";
    public static TSource Unique<TSource>(this IEnumerable<TSource> enumerable, Func<TSource, bool> predicate)
    {
        var source = enumerable.UniqueOrDefault(predicate);

        if (source is null)
        {
            throw new InvalidOperationException(_uniqueWithPredicateExceptionMessage);
        }

        return source;
    }
}
