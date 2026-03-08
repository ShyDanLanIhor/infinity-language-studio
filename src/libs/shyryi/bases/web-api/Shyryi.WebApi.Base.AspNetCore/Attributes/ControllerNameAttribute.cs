namespace Shyryi.WebApi.Base.AspNetCore.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class ControllerNameAttribute :
    Attribute
{
    public string Name { get; }
    public ControllerNameAttribute(string name)
    {
        Name = name;
    }
}
