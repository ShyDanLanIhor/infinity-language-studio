using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Attributes.Validations;
using System.Reflection;

namespace Shyryi.Shared.Base.Entities.Providers;

public static class ValidationInterceptorProvider
{
    private static readonly Type[] _interceptorTypes;

    static ValidationInterceptorProvider()
    {
        var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var interceptorAssembly = typeof(ValidatorAttribute).Assembly;

        var referencingAssemblies = allLoadedAssemblies.Where(assembly => !assembly.IsDefault())
                                                       .Where(assembly => assembly.GetReferencedAssemblies().Any(rs => rs.FullName == interceptorAssembly.FullName))
                                                       .ToArray();

        var types = referencingAssemblies.SelectMany(a => a.GetTypes());

        var interceptorTypes = types.Where(type => type.GetCustomAttribute<ValidationInterceptorAttribute>() is not null
                                                && type.IsStatic())
                                    .ToArray();

        _interceptorTypes = interceptorTypes;
    }

    public static Type? GetInterceptorByEntityType(Type entityType)
    {
        if (entityType is null) throw new ArgumentException(nameof(entityType));

        var interceptorType = _interceptorTypes.SingleOrDefault(type => type.GetCustomAttribute<ValidationInterceptorAttribute>()?.EntityType == entityType);

        return interceptorType;
    }

    public static IEnumerable<Type> GetGlobalInterceptors()
    {
        return _interceptorTypes.Where(type => type.GetCustomAttribute<ValidationInterceptorAttribute>()?.EntityType is null);
    }
}
