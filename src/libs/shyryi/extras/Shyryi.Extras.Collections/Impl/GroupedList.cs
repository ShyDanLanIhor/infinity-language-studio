using Shyryi.Extras.Collections.Interfaces;
using System.Collections;

namespace Shyryi.Extras.Collections.Impl;

public class GroupedList<TKey, TValue> :
    IGroupedList<TKey, TValue>
    where TKey : notnull
{
    private List<Item> _list = [];

    private Func<TValue, TKey> _keySelector;

    public bool _isDynamicKeySelection;
    public bool IsDynamicKeySelection
    {
        get => _isDynamicKeySelection;
        set
        {
            _isDynamicKeySelection = value;

            _list.ForEach(item => item.IsDynamicKeySelection = _isDynamicKeySelection);
        }
    }

    public GroupedList(Func<TValue, TKey> keySelector)
    {
        _keySelector = keySelector;
        _list = new List<Item>();
    }

    public GroupedList(int capacity, Func<TValue, TKey> keySelector)
    {
        _keySelector = keySelector;
        _list = new List<Item>(capacity);
    }

    public GroupedList(IEnumerable<TValue> values, Func<TValue, TKey> keySelector)
    {
        _keySelector = keySelector;
        _list = values.Select(CreateItem).ToList();
    }

    public IEnumerator<IGroupedListItem<TKey, TValue>> GetEnumerator() => _list.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(TValue value)
    {
        var listItem = CreateItem(value);

        _list.Add(listItem);
    }

    public void AddRange(IEnumerable<TValue> values)
    {
        var listItems = values.Select(CreateItem);

        _list.AddRange(listItems);
    }

    private Item CreateItem(TValue value)
    {
        var listItem = new Item(value, _keySelector, _isDynamicKeySelection);
        return listItem;
    }

    public bool Remove(Item item) => _list.Remove(item);

    public int RemoveAll(Predicate<IGroupedListItem<TKey, TValue>> predicate) => _list.RemoveAll(predicate);

    public int RemoveByItem(TValue value) => RemoveAll(item => item.Value?.Equals(value) ?? value is null);

    public int RemoveByKey(TKey key) => RemoveAll(item => item.Key.Equals(key));

    public void Clear() => _list.Clear();

    public bool Refresh()
    {
        _list.ForEach(item => item.Refresh());

        return true;
    }

    public class Item :
        IGroupedListItem<TKey, TValue>
    {
        public bool IsDynamicKeySelection { get; internal set; }

        public Func<TValue, TKey> KeySelector { get; internal set; }

        private TKey? _key;
        public TKey Key
        {
            get
            {
                if (IsDynamicKeySelection)
                {
                    return KeySelector(Value);
                }
                else
                {
                    _key ??= KeySelector(Value);
                    return _key;
                }
            }
            private set
            {
                _key = value;
            }
        }

        public TValue Value { get; set; }

        public Item(TValue value, Func<TValue, TKey> keySelector, bool isDynamicKeySelection)
        {
            Value = value;
            KeySelector = keySelector;
            IsDynamicKeySelection = isDynamicKeySelection;

            Refresh();
        }

        public bool Refresh()
        {
            Key = KeySelector(Value);

            return true;
        }
    }
}
