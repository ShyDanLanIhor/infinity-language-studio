using System.ComponentModel.DataAnnotations;

namespace Shyryi.Shared.Base.Attributes.Validations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public abstract class ValidateAttribute :
    Attribute
{
    public IEnumerable<ValidationResult> Validate(object obj, ValidationContext context)
    {
        var type = obj.GetType();

        if (!type.IsAssignableTo(ValidatedObjectType))
        {
            var result = new ValidationResult("Object is not of valid type");

            yield return result;
            yield break;
        }

        foreach (var result in ValidateObject(obj, context))
        {
            yield return result;
        }
    }

    protected abstract IEnumerable<ValidationResult> ValidateObject(object obj, ValidationContext context);

    public abstract Type ValidatedObjectType { get; }
}
