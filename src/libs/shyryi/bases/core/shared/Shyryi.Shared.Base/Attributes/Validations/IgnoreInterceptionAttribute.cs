namespace Shyryi.Shared.Base.Attributes.Validations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class IgnoreInterceptionAttribute :
    Attribute
{
}
