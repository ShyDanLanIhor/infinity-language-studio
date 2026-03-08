using Shyryi.Essentials.Attributes.Validations;
using Shyryi.Essentials.Utils;
using Shyryi.Shared.Base.Attributes.Validations;
using Shyryi.Shared.Base.Entities.Providers;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Shyryi.Shared.Base.Utils;

public static class ValidationUtil
{
    public class ValidationRequest
    {
        public bool CanValidateWithValidateAttribute { get; set; }
        public bool CanValidateWithValidators { get; set; }
    }

    public static IEnumerable<ValidationResult> ValidateObject(ValidationContext context, ValidationRequest request)
    {
        foreach (var result in SimpleValidationUtil.ValidateObject(context))
        {
            yield return result;
        }

        if (request.CanValidateWithValidateAttribute)
        {
            foreach (var result in ValidateWithValidateAttribute(context))
            {
                yield return result;
            }
        }

        if (request.CanValidateWithValidators)
        {
            foreach (var result in ValidateWithValidators(context))
            {
                yield return result;
            }
        }
    }

    private static IEnumerable<ValidationResult> ValidateWithValidateAttribute(ValidationContext context)
    {
        var ignoreAttr = context.ObjectType.GetCustomAttribute<IgnoreValidationAttribute>();

        var validateAttrs = context.ObjectType
                                   .GetCustomAttributes<ValidateAttribute>(true)
                                   .Where(attr => context.ObjectType.IsAssignableTo(attr.ValidatedObjectType))
                                   .ToArray();

        foreach (var validateAttr in validateAttrs)
        {
            var validateAttrType = validateAttr.GetType();

            if (ignoreAttr?.IgnoredAttributes.Any(ignoredType => ignoredType == validateAttrType) is true)
            {
                continue;
            }

            foreach (var result in validateAttr.Validate(context.ObjectInstance, context))
            {
                yield return result;
            }
        }
    }

    private static IEnumerable<ValidationResult> ValidateWithValidators(ValidationContext context)
    {
        var validatorType = ValidatorProvider.GetValidatorByEntityType(context.ObjectType);

        if (validatorType is null) yield break;

        var methods = validatorType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                   .Where(method => method.IsStatic
                                                 && method.GetCustomAttribute<ValidationMethodAttribute>() is not null
                                                 && method.ReturnType.IsAssignableTo(typeof(IEnumerable<ValidationResult>))
                                                 && method.GetCustomAttribute<IgnoreValidationAttribute>() is null);

        foreach (var method in methods)
        {
            var parameters = method.GetParameters();
            var paramValues = new object[parameters.Length];

            if (paramValues.Length > 0)
            {
                if (parameters.FirstOrDefault()?.ParameterType != context.ObjectType) continue;

                paramValues[0] = context.ObjectInstance;

                var isValidMethod = true;

                for (var index = 1; index < parameters.Length; index++)
                {
                    var parameter = parameters[index];
                    var paramType = parameter.ParameterType;

                    if (paramType == typeof(ValidationContext))
                    {
                        paramValues[index] = context;
                    }
                    else if (paramType == typeof(Type))
                    {
                        paramValues[index] = context.ObjectType;
                    }
                    else
                    {
                        isValidMethod = false;
                        break;
                    }
                }

                if (!isValidMethod) continue;
            }

            var results = method.Invoke(null, paramValues) as IEnumerable<ValidationResult>;

            if (results is null) continue;

            foreach (var result in results) yield return result;
        }
    }
}
