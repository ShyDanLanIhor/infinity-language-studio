using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Attributes.Assemblers;
using System.Reflection;

namespace Shyryi.Shared.Base.Entities.Providers;

public static class AssemblerProvider
{
    private static readonly Type[] _assemblerTypes;

    static AssemblerProvider()
    {
        var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var attributeAssembly = typeof(AssemblerAttribute).Assembly;

        var referencingAssemblies = allLoadedAssemblies.Where(assembly => !assembly.IsDefault())
                                                       .Where(assembly => assembly.GetReferencedAssemblies().Any(rs => rs.FullName == attributeAssembly.FullName))
                                                       .ToArray();

        var types = referencingAssemblies.SelectMany(a => a.GetTypes());

        var assemblerTypes = types.Where(type => type.GetCustomAttribute<AssemblerAttribute>() is not null
                                              && type.IsStatic())
                                  .ToArray();

        _assemblerTypes = assemblerTypes;
    }

    public static Type? GetAssemblerByEntityType(Type entityType)
    {
        if (entityType is null) throw new ArgumentException(nameof(entityType));

        var assemblerType = _assemblerTypes.SingleOrDefault(type => type.GetCustomAttribute<AssemblerAttribute>()!.EntityType == entityType);

        return assemblerType;
    }
}
