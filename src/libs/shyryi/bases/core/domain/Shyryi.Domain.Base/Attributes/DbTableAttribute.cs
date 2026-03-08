namespace Shyryi.Domain.Base.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class DbTableAttribute :
    Attribute
{
    public string? Name { get; set; }
}
