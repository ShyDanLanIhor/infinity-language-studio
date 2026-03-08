using Shyryi.Essentials.Utils;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Essentials.Interfaces.Validations;

public interface IAttributeBasedValidatable :
    IValidatableObject
{
    IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
        => SimpleValidationUtil.ValidateObject(validationContext);
}
