using Shyryi.Essentials.Utils;
using Shyryi.Extras.Collections.Impl;
using Shyryi.Extras.Collections.Interfaces;

namespace Shyryi.Extras.Collections.Utils;

public static class FlaggableListUtil
{
    public static FlaggableList<TValue> ToFlaggableList<TValue>(this IEnumerable<TValue> enumerable)
    {
        if (enumerable is FlaggableList<TValue> flaggables) return flaggables;

        return new(enumerable);
    }

    public static bool CheckAllUnflagged<TValue>(this IFlaggableList<TValue> flaggables)
        => flaggables.CheckAllFlagStates(false);

    public static bool ContainsFlagged<TValue>(this IFlaggableList<TValue> flaggables)
        => flaggables.ContainsFlagStates(true);

    public static void ContainsUnflagged<TValue>(this IFlaggableList<TValue> flaggables)
        => flaggables.ContainsFlagStates(false);

    public static void UnflagAll<TValue>(this IFlaggableList<TValue> flaggables)
        => flaggables.SetAllFlagStates(false);

    public static bool FlagFirst<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetFirstFlagState(predicate, true);

    public static bool FlagLast<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetLastFlagState(predicate, true);

    public static bool FlagSingle<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetSingleFlagState(predicate, true);

    public static bool FlagUnique<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetUniqueFlagState(predicate, true);

    public static bool UnflagFirst<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetFirstFlagState(predicate, false);

    public static bool UnflagLast<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetLastFlagState(predicate, false);

    public static bool UnflagSingle<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetSingleFlagState(predicate, false);

    public static bool UnflagUnique<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate)
        => flaggables.SetUniqueFlagState(predicate, false);

    internal static bool CheckAllFlagStates<TValue>(this IFlaggableList<TValue> flaggables, bool value)
        => flaggables.All(flaggable => flaggable.IsFlagged == value);

    internal static void SetAllFlagStates<TValue>(this IFlaggableList<TValue> flaggables, bool value)
    {
        if (flaggables is IMultiFlaggableList<TValue> && value is true) return;

        flaggables.ForEach(flaggable => flaggable.IsFlagged = value);
    }

    internal static bool ContainsFlagStates<TValue>(this IFlaggableList<TValue> flaggables, bool value)
        => flaggables.Any(flaggable => flaggable.IsFlagged == value);

    internal static bool SetFirstFlagState<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate, bool value)
    {
        if (flaggables is not IMultiFlaggableList<TValue> && value is true && flaggables.ContainsFlagged()) flaggables.UnflagAll();

        return flaggables.FirstOrDefault(flaggable => predicate(flaggable.Value))?.IsFlagged ?? false;
    }

    internal static bool SetLastFlagState<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate, bool value)
    {
        if (flaggables is not IMultiFlaggableList<TValue> && value is true && flaggables.ContainsFlagged()) flaggables.UnflagAll();

        return flaggables.LastOrDefault(flaggable => predicate(flaggable.Value))?.IsFlagged ?? false;
    }

    internal static bool SetSingleFlagState<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate, bool value)
    {
        if (flaggables is not IMultiFlaggableList<TValue> && value is true && flaggables.ContainsFlagged()) flaggables.UnflagAll();

        return flaggables.SingleOrDefault(flaggable => predicate(flaggable.Value))?.IsFlagged ?? false;
    }

    internal static bool SetUniqueFlagState<TValue>(this IFlaggableList<TValue> flaggables, Func<TValue, bool> predicate, bool value)
    {
        if (flaggables is not IMultiFlaggableList<TValue> && value is true && flaggables.ContainsFlagged()) flaggables.UnflagAll();

        return flaggables.UniqueOrDefault(flaggable => predicate(flaggable.Value))?.IsFlagged ?? false;
    }
}
