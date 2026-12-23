namespace Shyryi.Shared.Base.Enums;

// Ordered: each level includes the operations of the previous one.
public enum EntityAccess
{
    Readonly,
    AppendOnly,
    Crud,
}
