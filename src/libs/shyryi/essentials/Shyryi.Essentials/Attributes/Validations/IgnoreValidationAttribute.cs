namespace Shyryi.Essentials.Attributes.Validations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class IgnoreValidationAttribute :
    Attribute
{
    public Type[] IgnoredAttributes { get; set; } = [];
}
