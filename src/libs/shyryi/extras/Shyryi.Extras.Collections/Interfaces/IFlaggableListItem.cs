namespace Shyryi.Extras.Collections.Interfaces;

public interface IFlaggableListItem<TValue>
{
    TValue Value { get; set; }

    bool IsFlagged { get; set; }

    bool? WasFlagged { get; }

    bool? HadBeenFlagged { get; }

    bool FlagInitState { get; }
}
