namespace Shyryi.Shared.Base.Attributes.Validations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public abstract class ValidatorAttribute :
    Attribute
{
    public abstract Type EntityType { get; }
}
