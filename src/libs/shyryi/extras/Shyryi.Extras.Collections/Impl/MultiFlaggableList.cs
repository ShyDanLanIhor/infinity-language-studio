using Shyryi.Extras.Collections.Interfaces;

namespace Shyryi.Extras.Collections.Impl;
public class MultiFlaggableList<TValue> :
    FlaggableList<TValue>,
    IMultiFlaggableList<TValue>
{

    public MultiFlaggableList() : base() { }

    public MultiFlaggableList(int capacity) : base(capacity) { }

    public MultiFlaggableList(IEnumerable<TValue> values) : base(values) { }
}
