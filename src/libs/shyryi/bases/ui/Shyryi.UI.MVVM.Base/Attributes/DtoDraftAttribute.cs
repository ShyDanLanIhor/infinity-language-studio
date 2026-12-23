namespace Shyryi.UI.MVVM.Base.Attributes;

// Marks a partial class as the draft of a DTO; Shyryi.UI.MVVM.Gen generates its properties and change tracking.
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class DtoDraftAttribute :
    Attribute
{
    public DtoDraftAttribute(Type dtoType)
    {
        DtoType = dtoType;
    }

    public Type DtoType { get; }
}
