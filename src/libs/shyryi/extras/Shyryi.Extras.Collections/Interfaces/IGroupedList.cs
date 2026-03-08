namespace Shyryi.Extras.Collections.Interfaces;

public interface IGroupedList<TKey, TValue> :
    IEnumerable<IGroupedListItem<TKey, TValue>>
    where TKey : notnull
{
    public bool IsDynamicKeySelection { get; set; }

    void Add(TValue value);

    void AddRange(IEnumerable<TValue> values);

    int RemoveAll(Predicate<IGroupedListItem<TKey, TValue>> predicate);

    int RemoveByItem(TValue value);

    int RemoveByKey(TKey key);

    void Clear();

    bool Refresh();
}
