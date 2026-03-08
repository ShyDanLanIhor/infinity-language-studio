using Shyryi.Essentials.Enums;
using Shyryi.Essentials.Interfaces;
using Shyryi.Essentials.Interfaces.WithId;

namespace Shyryi.Essentials.Utils;

public static class EditStateUtil
{
    public static bool IsUnspecified(this IEditable editable)
        => editable.EditState == EditState.Unspecified;

    public static bool IsBlank(this IEditable editable)
        => editable.EditState == EditState.Blank;

    public static bool IsUnchanged(this IEditable editable)
        => editable.EditState == EditState.Unchanged;

    public static bool IsEdited(this IEditable editable)
        => editable.EditState == EditState.Edited;

    public static bool IsNew(this IEditable editable)
        => editable.EditState == EditState.New;

    public static bool IsRemoved(this IEditable editable)
        => editable.EditState == EditState.Removed;

    public static bool IsDirty(this IEditable editable)
        => editable.EditState == EditState.New
        || editable.EditState == EditState.Edited
        || editable.EditState == EditState.Removed;

    public static bool IsNonexistent(this IEditable editable)
        => editable.EditState == EditState.New
        || editable.EditState == EditState.Blank;

    public static bool IsExistent(this IEditable editable)
        => editable.EditState == EditState.Unchanged
        || editable.EditState == EditState.Edited
        || editable.EditState == EditState.Removed;

    public static bool IsRetained(this IEditable editable)
        => editable.EditState == EditState.Unchanged
        || editable.EditState == EditState.Edited;

    public static void MarkNew(this IEditable editable)
    {
        switch (editable)
        {
            case IIdentifiable<int> intIdentifiable:
                intIdentifiable.Id = 0;
                break;
            default:
                break;
        }

        editable.EditState = EditState.New;
    }

    public static void MarkDirty(this IEditable editable)
    {
        if (editable.EditState == EditState.Unchanged)
        {
            editable.EditState = EditState.Edited; // it means node already existed
        }

        if (editable.EditState == EditState.Blank)
        {
            editable.EditState = EditState.New;
        }
    }

    public static void MarkBlanked(this IEditable editable)
    {
        if (editable.EditState != EditState.Blank)
        {
            editable.EditState = EditState.Blank;
        }
    }

    public static void MarkRemoved(this IEditable editable)
    {
        if (editable.EditState == EditState.Unchanged || editable.EditState == EditState.Edited)
        {
            editable.EditState = EditState.Removed; // it means node already existed
        }

        if (editable.EditState == EditState.New)
        {
            editable.EditState = EditState.Blank;
        }
    }

    public static IEnumerable<TSource> SelectForUpdate<TSource>(this IEnumerable<TSource> enumerable)
        where TSource : IEditable
    {
        return enumerable.Where(item => item.IsDirty());
    }

    public static IEnumerable<TSource> OrderByUpdatePosition<TSource>(this IEnumerable<TSource> enumerable)
        where TSource : IEditable
    {
        return enumerable.OrderBy(item => item.EditState.GetUpdatePosition());
    }

    public static int GetUpdatePosition(this EditState state)
        => state switch
        {
            EditState.Edited => 1,
            EditState.New => 2,
            EditState.Removed => 3,
            _ => -1,
        };
}
