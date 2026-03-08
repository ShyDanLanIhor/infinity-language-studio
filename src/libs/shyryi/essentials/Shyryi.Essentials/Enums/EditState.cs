namespace Shyryi.Essentials.Enums;

public enum EditState
{
    Unspecified,
    Blank = 1,      // new item placeholder, not eligible for save
    Unchanged = 2,  // item which is saved on server and not modified
    Edited = 3,     // item which is saved on server and is modified
    New = 4,        // newly added item
    Removed = 5     // item to remove from server
}
