namespace Shyryi.Shared.Base.Attributes.Validations;

public class ValidationInterceptorAttribute :
    Attribute
{
    public Type? EntityType { get; set; }
}
