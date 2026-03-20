using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.UI.MVVM.Base.Attributes;

namespace Shyryi.UI.MVVM.Infra;

public static class VmFactory
{
    private const BindingFlags PropertyBindingFlags =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _injectablePropertiesCache = new();

    public static TVm Create<TVm>(TVm target, IServiceProvider services)
        where TVm : class
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(services);

        InjectNullableServices(target, services);
        return target;
    }

    public static TVm Create<TVm>(IServiceProvider services)
        where TVm : class
    {
        ArgumentNullException.ThrowIfNull(services);

        var target = ActivatorUtilities.CreateInstance<TVm>(services);
        return Create(target, services);
    }

    private static void InjectNullableServices(object target, IServiceProvider services)
    {
        var properties = _injectablePropertiesCache.GetOrAdd(target.GetType(), DiscoverInjectableProperties);

        foreach (var property in properties)
        {
            var service = services.GetService(property.PropertyType);
            property.SetValue(target, service);
        }
    }

    private static PropertyInfo[] DiscoverInjectableProperties(Type type)
    {
        var nullabilityContext = new NullabilityInfoContext();
        var result = new List<PropertyInfo>();

        foreach (var property in type.GetProperties(PropertyBindingFlags))
        {
            if (property.GetCustomAttribute<NullableProvidedServiceAttribute>(inherit: true) is null)
                continue;

            if (property.SetMethod is null)
                throw new InvalidOperationException(
                    $"Property '{type.Name}.{property.Name}' marked with [NullableProvidedService] must have a setter (use 'init' or 'set').");

            var nullabilityInfo = nullabilityContext.Create(property);
            if (nullabilityInfo.WriteState != NullabilityState.Nullable)
                throw new InvalidOperationException(
                    $"Property '{type.Name}.{property.Name}' marked with [NullableProvidedService] must be nullable.");

            result.Add(property);
        }

        return result.ToArray();
    }
}
