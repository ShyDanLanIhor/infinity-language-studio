using Shyryi.Essentials.Attributes.Validations;
using Shyryi.Shared.Base.Entities.Results;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Shyryi.Essentials.Utils;

public static class SimpleValidationUtil
{
    public static IEnumerable<ValidationResult> ValidateObject(ValidationContext context)
    {
        if (context.ObjectInstance is null)
        {
            var error = new ValidationResult("Entity cannot be null.");

            yield return error;
            yield break;
        }

        var objIgnoreAttr = context.ObjectType.GetCustomAttribute<IgnoreValidationAttribute>();
        if (objIgnoreAttr?.IgnoredAttributes.IsEmpty() ?? false) yield break;

        var objValidationAttributes = context.ObjectType
                                             .GetCustomAttributes<ValidationAttribute>()
                                             .Where(attr => objIgnoreAttr?.IgnoredAttributes.Contains(attr.GetType()) is false);

        foreach (var validationAttribute in objValidationAttributes)
        {
            var validationResult = validationAttribute.GetValidationResult(context.ObjectInstance, context);

            if (validationResult is null) continue;

            var detailedValidationResult = new DetailedValidationResult(validationResult)
            {
                ValidatorObject = validationAttribute,
                ValidatorType = validationAttribute.GetType(),
            };

            yield return detailedValidationResult;
        }

        var properties = context.ObjectType.GetProperties();

        foreach (var property in properties)
        {
            var ignoreAttr = property.GetCustomAttribute<IgnoreValidationAttribute>();

            if (ignoreAttr?.IgnoredAttributes.IsEmpty() ?? false) continue;

            var memberContext = new ValidationContext(context.ObjectInstance)
            {
                MemberName = property.Name
            };

            var validationAttributes = property.GetCustomAttributes<ValidationAttribute>()
                                               .Where(attr => ignoreAttr?.IgnoredAttributes.Contains(attr.GetType()) is false);

            foreach (var validationAttribute in validationAttributes)
            {
                var validationResult = validationAttribute.GetValidationResult(context.ObjectInstance, memberContext);

                if (validationResult is null) continue;

                var detailedValidationResult = new DetailedValidationResult(validationResult)
                {
                    ValidatorObject = validationAttribute,
                    ValidatorType = validationAttribute.GetType(),
                };

                yield return detailedValidationResult;
            }
        }
    }
}
