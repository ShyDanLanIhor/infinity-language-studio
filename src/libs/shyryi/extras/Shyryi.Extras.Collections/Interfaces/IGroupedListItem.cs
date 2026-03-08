namespace Shyryi.Extras.Collections.Interfaces;

public interface IGroupedListItem<TKey, TValue>
    where TKey : notnull
{
    public bool IsDynamicKeySelection { get; }

    public Func<TValue, TKey> KeySelector { get; }

    TKey Key { get; }

    TValue Value { get; }

    bool Refresh();
}
