namespace Shyryi.Outres.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class OutresTemplateAttribute :
    Attribute
{
    public required Type TemplateType { get; set; }
}
