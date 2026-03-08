namespace Shyryi.Outres.Attributes;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class GenerateOutresByTemplateAttribute :
    Attribute
{
    public required Type TemplateType { get; set; }

    public required string GeneratedClassName { get; set; }

    public string? GeneratedClassParentName { get; set; }
}
