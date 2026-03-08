using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Attributes.Validations;
using System.Reflection;

namespace Shyryi.Shared.Base.Entities.Providers;

public static class ValidatorProvider
{
    private static readonly Type[] _validatorTypes;

    static ValidatorProvider()
    {
        var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var validatorAssembly = typeof(ValidatorAttribute).Assembly;

        var referencingAssemblies = allLoadedAssemblies.Where(assembly => !assembly.IsDefault())
                                                       .Where(assembly => assembly.GetReferencedAssemblies().Any(rs => rs.FullName == validatorAssembly.FullName))
                                                       .ToArray();

        var types = referencingAssemblies.SelectMany(a => a.GetTypes());

        var validatorTypes = types.Where(type => type.GetCustomAttribute<ValidatorAttribute>() is not null
                                              && type.IsStatic())
                                  .ToArray();

        _validatorTypes = validatorTypes;
    }

    public static Type? GetValidatorByEntityType(Type entityType)
    {
        if (entityType is null) throw new ArgumentException(nameof(entityType));

        var validatorType = _validatorTypes.SingleOrDefault(type => type.GetCustomAttribute<ValidatorAttribute>()!.EntityType == entityType);

        return validatorType;
    }
}
