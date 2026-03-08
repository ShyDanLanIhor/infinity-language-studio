namespace Shyryi.Shared.Base.Attributes.Assemblers;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false, AllowMultiple = false)]
public abstract class AssemblerAttribute :
    Attribute
{
    public abstract Type EntityType { get; }
}
