using Shyryi.Shared.Base.Utils;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Shared.Base.Interfaces;

public interface IValidatableDbEntity :
    IValidatableObject
{
    IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext context)
    {
        var validationResults = ValidationUtil.ValidateObject(context, ValidationRequest).ToArray();

        var interceptedResults = ValidationInterceptorUtil.Intercept(validationResults, context).ToArray();

        return interceptedResults;
    }

    ValidationUtil.ValidationRequest ValidationRequest => new ValidationUtil.ValidationRequest
    {
        CanValidateWithValidateAttribute = true,
        CanValidateWithValidators = true,
    };
}
