using Shyryi.Essentials.Utils;
using Shyryi.Extras.Collections.Impl;
using Shyryi.Extras.Collections.Interfaces;

namespace Shyryi.Extras.Collections.Utils;

public static class MultiFlaggableListUtil
{
    public static MultiFlaggableList<TValue> ToMultiFlaggableList<TValue>(this IEnumerable<TValue> enumerable)
    {
        if (enumerable is MultiFlaggableList<TValue> flaggables) return flaggables;

        return new MultiFlaggableList<TValue>(enumerable);
    }

    public static int Flag<TValue>(this IMultiFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetFlagStates(predicate, true);

    public static int Unflag<TValue>(this IMultiFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetFlagStates(predicate, false);

    public static bool CheckAllFlagged<TValue>(this IMultiFlaggableList<TValue> flaggables)
        => flaggables.CheckAllFlagStates(true);

    public static void FlagAll<TValue>(this IMultiFlaggableList<TValue> flaggables)
        => flaggables.SetAllFlagStates(true);

    internal static int SetFlagStates<TValue>(this IMultiFlaggableList<TValue> flaggables, Func<TValue, bool> predicate, bool value)
    {
        var toChangeState = flaggables.Where(flaggable => predicate(flaggable.Value));

        toChangeState.ForEach(flaggable => flaggable.IsFlagged = value);

        return toChangeState.Count();
    }
}
