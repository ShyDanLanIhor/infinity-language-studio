using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.UI.MVVM.Base.Attributes;

namespace Shyryi.UI.MVVM.Infra;

public static class VmFactory
{
    private const DynamicallyAccessedMemberTypes InjectableMembers =
        DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.NonPublicProperties;

    private const BindingFlags PropertyBindingFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    // Properties are discovered on TVm, not on the runtime type, so the trimmer keeps exactly what is injected.
    public static TVm Create<[DynamicallyAccessedMembers(InjectableMembers)] TVm>(TVm target, IServiceProvider services)
        where TVm : class
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(services);

        foreach (var property in InjectableProperties<TVm>.Value)
        {
            var service = services.GetService(property.PropertyType);
            property.SetValue(target, service);
        }

        return target;
    }

    public static TVm Create<[DynamicallyAccessedMembers(InjectableMembers | DynamicallyAccessedMemberTypes.PublicConstructors)] TVm>(IServiceProvider services)
        where TVm : class
    {
        ArgumentNullException.ThrowIfNull(services);

        var target = ActivatorUtilities.CreateInstance<TVm>(services);
        return Create(target, services);
    }

    private static class InjectableProperties<[DynamicallyAccessedMembers(InjectableMembers)] TVm>
    {
        public static readonly PropertyInfo[] Value = DiscoverInjectableProperties(typeof(TVm));
    }

    // Nullability is enforced at compile time by SHI0001; NullabilityInfoContext is disabled in trimmed apps (iOS).
    private static PropertyInfo[] DiscoverInjectableProperties([DynamicallyAccessedMembers(InjectableMembers)] Type type)
    {
        var result = new List<PropertyInfo>();

        foreach (var property in type.GetProperties(PropertyBindingFlags))
        {
            if (property.GetCustomAttribute<NullableProvidedServiceAttribute>(inherit: true) is null)
                continue;

            if (property.SetMethod is null)
                throw new InvalidOperationException(
                    $"Property '{type.Name}.{property.Name}' marked with [NullableProvidedService] must have a setter (use 'init' or 'set').");

            result.Add(property);
        }

        return result.ToArray();
    }
}
