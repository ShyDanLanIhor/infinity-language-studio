namespace Shyryi.Outres.Attributes;

[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
public class NamedCtorNewUtilAttribute :
    Attribute
{
    public string MethodName { get; set; } = "NamedCtor";
}
