using Shyryi.Shared.Base.Attributes.Validations;
using Shyryi.Shared.Base.Entities.Providers;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Shyryi.Shared.Base.Utils;

public static class ValidationInterceptorUtil
{
    public static IEnumerable<ValidationResult> Intercept(IEnumerable<ValidationResult> validationResults, ValidationContext context)
    {
        foreach (var interceptedResult in InterceptForEntity(validationResults, context))
        {
            yield return interceptedResult;
        }

        foreach (var interceptedResult in GlobalIntercept(validationResults, context))
        {
            yield return interceptedResult;
        }
    }

    private static IEnumerable<ValidationResult> InterceptForEntity(IEnumerable<ValidationResult> validationResults, ValidationContext context)
    {
        var interceptorType = ValidationInterceptorProvider.GetInterceptorByEntityType(context.ObjectType);

        if (interceptorType is null) yield break;

        foreach (var interceptedResult in InterceptInternal(interceptorType, validationResults, context))
        {
            yield return interceptedResult;
        }
    }

    public static IEnumerable<ValidationResult> GlobalIntercept(IEnumerable<ValidationResult> validationResults, ValidationContext context)
    {
        var interceptorTypes = ValidationInterceptorProvider.GetGlobalInterceptors();

        foreach (var interceptorType in interceptorTypes)
        {
            foreach (var interceptedResult in InterceptInternal(interceptorType, validationResults, context))
            {
                yield return interceptedResult;
            }
        }
    }

    private static IEnumerable<ValidationResult> InterceptInternal(Type interceptorType, IEnumerable<ValidationResult> validationResults, ValidationContext context)
    {
        var methods = interceptorType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                                     .Where(method => method.IsStatic
                                                   && method.GetCustomAttribute<ValidationInterceptionAttribute>() is not null
                                                   && method.ReturnType.IsAssignableTo(typeof(IEnumerable<ValidationResult>))
                                                   && method.GetCustomAttribute<IgnoreInterceptionAttribute>() is null);

        foreach (var method in methods)
        {
            var parameters = method.GetParameters();

            if (parameters.FirstOrDefault()?.ParameterType != typeof(IEnumerable<ValidationResult>)) continue;

            var paramValues = new object[parameters.Length];
            paramValues[0] = validationResults;

            var isValidMethod = true;

            for (var index = 1; index < parameters.Length; index++)
            {
                var parameter = parameters[index];
                var paramType = parameter.ParameterType;

                if (paramType == typeof(ValidationContext))
                {
                    paramValues[index] = context;
                }
                else if (paramType == context.ObjectType)
                {
                    paramValues[index] = context.ObjectInstance;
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

            var interceptedResults = method.Invoke(null, paramValues) as IEnumerable<ValidationResult>;

            if (interceptedResults is null) continue;

            foreach (var interceptedResult in interceptedResults) yield return interceptedResult;
        }
    }
}
