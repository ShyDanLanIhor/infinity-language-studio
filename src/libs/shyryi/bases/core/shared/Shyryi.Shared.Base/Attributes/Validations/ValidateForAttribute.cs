using System.ComponentModel.DataAnnotations;

namespace Shyryi.Shared.Base.Attributes.Validations;

public abstract class ValidateForAttribute<TValue> :
    ValidateAttribute
{
    public IEnumerable<ValidationResult> Validate(TValue value, ValidationContext context) => ValidateFor(value, context);

    protected abstract IEnumerable<ValidationResult> ValidateFor(TValue value, ValidationContext context);

    protected sealed override IEnumerable<ValidationResult> ValidateObject(object obj, ValidationContext context)
    {
        if (obj is TValue value)
        {
            foreach (var result in Validate(value, context))
            {
                yield return result;
            }
        }
        else
        {
            var result = new ValidationResult("Object is not of valid type");

            yield return result;
        }
    }

    public override Type ValidatedObjectType => typeof(TValue);
}
