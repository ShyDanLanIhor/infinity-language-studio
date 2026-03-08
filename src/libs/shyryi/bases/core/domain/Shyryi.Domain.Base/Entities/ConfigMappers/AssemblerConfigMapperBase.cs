using Shyryi.Essentials.Entities.ConfigMappers;
using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Shared.Base.Attributes.Assemblers;
using System.Reflection;

namespace Shyryi.Domain.Base.Entities.ConfigMappers;

public abstract class AssemblerConfigMapperBase<TResult> :
    ConfigMapperBase<TResult>
{
    static AssemblerConfigMapperBase()
    {
        var allLoadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

        var attributeAssembly = typeof(AssemblerAttribute).Assembly;

        var referencingAssemblies = allLoadedAssemblies.Where(assembly => !assembly.IsDefault())
                                                       .Where(assembly => assembly.GetReferencedAssemblies().Any(rs => rs.FullName == attributeAssembly.FullName))
                                                       .ToArray();

        var types = referencingAssemblies.SelectMany(a => a.GetTypes());

        var assemblerTypes = types.Where(type => type.GetCustomAttributes<AssemblerAttribute>().Any()
                                              && type.IsStatic())
                                  .ToArray();

        _assemblerTypes = assemblerTypes;
    }

    private static readonly Type[] _assemblerTypes;

    public AssemblerConfigMapperBase()
    {
    }

    protected Type[] GetAssemblersByEntityType(Type entityType)
    {
        if (entityType is null)
        {
            throw new ArgumentException(nameof(entityType));
        }

        return _assemblerTypes.Where(type => type.GetCustomAttribute<AssemblerAttribute>()?.EntityType == entityType)
                              .ToArray();
    }

    protected Type[] GetAssemblersByEntityTypes(IEnumerable<Type> entityTypes)
    {
        if (entityTypes is null)
        {
            throw new ArgumentException(nameof(entityTypes));
        }

        return _assemblerTypes.Where(type => entityTypes.Contains(type.GetCustomAttribute<AssemblerAttribute>()?.EntityType))
                              .ToArray();
    }
}
