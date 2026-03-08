using System.Collections;
using System.ComponentModel;

namespace Shyryi.Essentials.Entities.Collections;

[EditorBrowsable(EditorBrowsableState.Never)]
public class BasicIListDecorator<TSource> :
    IList<TSource>,
    IList,
    IReadOnlyList<TSource>
{
    protected virtual List<TSource> DecoratedList { get; set; } = [];

    public virtual TSource this[int index]
    {
        get => DecoratedList[index];
        set => DecoratedList[index] = value;
    }

    public virtual int Count => DecoratedList.Count;

    bool IList.IsReadOnly => ((IList)DecoratedList).IsReadOnly;

    bool ICollection<TSource>.IsReadOnly => ((ICollection<TSource>)DecoratedList).IsReadOnly;

    bool IList.IsFixedSize => ((IList)DecoratedList).IsFixedSize;

    bool ICollection.IsSynchronized => ((IList)DecoratedList).IsSynchronized;

    object ICollection.SyncRoot => ((IList)DecoratedList).SyncRoot;

    object? IList.this[int index] { get => ((IList)DecoratedList)[index]; set => ((IList)DecoratedList)[index] = value; }

    public virtual void Add(TSource item) => DecoratedList.Add(item);

    public virtual void Clear() => DecoratedList.Clear();

    public virtual bool Contains(TSource item) => DecoratedList.Contains(item);

    public virtual void CopyTo(TSource[] array, int arrayIndex) => DecoratedList.CopyTo(array, arrayIndex);

    public virtual IEnumerator<TSource> GetEnumerator() => DecoratedList.GetEnumerator();

    public virtual int IndexOf(TSource item) => DecoratedList.IndexOf(item);

    public virtual void Insert(int index, TSource item) => DecoratedList.Insert(index, item);

    public virtual bool Remove(TSource item) => DecoratedList.Remove(item);

    public virtual void RemoveAt(int index) => DecoratedList.RemoveAt(index);

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)DecoratedList).GetEnumerator();

    int IList.Add(object? value) => ((IList)DecoratedList).Add(value);

    bool IList.Contains(object? value) => ((IList)DecoratedList).Contains(value);

    int IList.IndexOf(object? value) => ((IList)DecoratedList).IndexOf(value);

    void IList.Insert(int index, object? value) => ((IList)DecoratedList).Insert(index, value);

    void IList.Remove(object? value) => ((IList)DecoratedList).Remove(value);

    void ICollection.CopyTo(Array array, int index) => ((IList)DecoratedList).CopyTo(array, index);
}
