using Shyryi.Extras.Collections.Interfaces;
using System.Collections;

namespace Shyryi.Extras.Collections.Impl;

public class FlaggableList<TValue> :
    IFlaggableList<TValue>
{
    private List<Item> _list = [];

    public FlaggableList()
    {
        _list = new List<Item>();
    }

    public FlaggableList(int capacity)
    {
        _list = new List<Item>(capacity);
    }

    public FlaggableList(IEnumerable<TValue> values)
    {
        _list = values.Select(value => new Item(value)).ToList();
    }

    public void Add(TValue value) => _list.Add(new Item(value));

    public void AddRange(IEnumerable<TValue> values) => _list.AddRange(values.Select(value => new Item(value)));

    public bool Remove(TValue value) => _list.RemoveAll(flaggable => flaggable.Value?.Equals(value) ?? value is null) > 0;

    public int RemoveAll(Predicate<TValue> predicate) => _list.RemoveAll(flaggable => predicate(flaggable.Value));

    public int RemoveFlagged(Predicate<TValue> predicate) => _list.RemoveAll(flaggable => flaggable.IsFlagged);

    public int RemoveRange(IEnumerable<TValue> values)
    {
        var count = 0;

        foreach (var value in values)
        {
            if (Remove(value)) count++;
        }

        return count;
    }

    public int RemoveUnflagged(Predicate<TValue> predicate) => _list.RemoveAll(flaggable => !flaggable.IsFlagged);

    public void Clear() => _list.Clear();

    public IEnumerator<IFlaggableListItem<TValue>> GetEnumerator() => _list.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public class Item :
        IFlaggableListItem<TValue>
    {
        public TValue Value { get; set; } = default!;

        public Item(TValue value, bool flag = false)
        {
            FlagInitState = flag;
            IsFlagged = flag;
            Value = value;
        }

        private bool _isFlagged;
        public bool IsFlagged
        {
            get => _isFlagged;
            set
            {
                HadBeenFlagged = WasFlagged;

                WasFlagged = _isFlagged;

                _isFlagged = value;
                FlagStateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool? WasFlagged { get; protected set; }

        public bool? HadBeenFlagged { get; protected set; }

        public bool FlagInitState { get; protected set; }

        public delegate void FlagStateChangedEventHandler(IFlaggableListItem<TValue> sender, EventArgs e);

        public event FlagStateChangedEventHandler? FlagStateChanged;
    }
}
