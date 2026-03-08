using Shyryi.Essentials.Utils;
using Shyryi.Extras.Collections.Impl;
using Shyryi.Extras.Collections.Interfaces;

namespace Shyryi.Extras.Collections.Utils;

public static class GroupedListUtil
{
    public static GroupedList<TKey, TValue> ToGroupedList<TKey, TValue>(this IEnumerable<TValue> enumerable, Func<TValue, TKey> keySelector)
        where TKey : notnull
        => new GroupedList<TKey, TValue>(enumerable, keySelector);

    public static IEnumerable<IGroupedListItem<TKey, TValue>> WhereKeyEquals<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TKey key)
        where TKey : notnull
        => grouped.Where(item => item.Key.Equals(key));

    public static bool ContainsKey<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TKey key)
        where TKey : notnull
        => grouped.Where(item => item.Key.Equals(key)).Any();

    public static IEnumerable<IGroupedListItem<TKey, TValue>> WhereValueEquals<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.Where(item => item.Value?.Equals(value) ?? value is null);

    public static bool ContainsValue<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.Where(item => item.Value?.Equals(value) ?? value is null).Any();

    public static IGroupedListItem<TKey, TValue>? FirstByValue<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.First(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? LastByValue<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.Last(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? SingleByValue<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.Single(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? UniqueByValue<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.Unique(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? FirstByValueOrDefault<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.FirstOrDefault(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? LastByValueOrDefault<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.LastOrDefault(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? SingleByValueOrDefault<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.SingleOrDefault(item => item.Value?.Equals(value) ?? value is null);

    public static IGroupedListItem<TKey, TValue>? UniqueByValueOrDefault<TKey, TValue>(this IGroupedList<TKey, TValue> grouped, TValue value)
        where TKey : notnull
        => grouped.UniqueOrDefault(item => item.Value?.Equals(value) ?? value is null);
}
