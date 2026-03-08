namespace Shyryi.Extras.Collections.Interfaces;

public interface IFlaggableList<TValue> :
    IEnumerable<IFlaggableListItem<TValue>>
{
    void Add(TValue value);

    void AddRange(IEnumerable<TValue> values);

    bool Remove(TValue value);

    int RemoveRange(IEnumerable<TValue> values);

    int RemoveAll(Predicate<TValue> predicate);

    int RemoveFlagged(Predicate<TValue> predicate);

    int RemoveUnflagged(Predicate<TValue> predicate);

    void Clear();
}
