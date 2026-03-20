using System.Collections.Concurrent;
using System.Reflection;
using Castle.DynamicProxy;

namespace Shyryi.Extras.Castle.DtoProxies;

internal sealed class DtoProxyInterceptor<TDto> :
    IInterceptor
    where TDto : class
{
    private static readonly ConcurrentDictionary<string, PropertyInfo> _propertyCache = new();

    private readonly TDto _original;
    private readonly Action<string> _onPropertyChanged;
    private readonly HashSet<string> _dirtyProperties = new();

    public DtoProxyInterceptor(TDto original, Action<string> onPropertyChanged)
    {
        _original = original;
        _onPropertyChanged = onPropertyChanged;
    }

    public bool IsDirty => _dirtyProperties.Count > 0;

    public IReadOnlyCollection<string> DirtyProperties => _dirtyProperties;

    public bool IsPropertyDirty(string name) => _dirtyProperties.Contains(name);

    public void AcceptChanges() => _dirtyProperties.Clear();

    public void Intercept(IInvocation invocation)
    {
        invocation.Proceed();

        var method = invocation.Method;
        if (!method.IsSpecialName || !method.Name.StartsWith("set_", StringComparison.Ordinal))
            return;

        var propertyName = method.Name.Substring(4);
        var newValue = invocation.Arguments[invocation.Arguments.Length - 1];
        var originalValue = GetOriginalValue(propertyName);

        if (Equals(originalValue, newValue))
            _dirtyProperties.Remove(propertyName);
        else
            _dirtyProperties.Add(propertyName);

        _onPropertyChanged(propertyName);
    }

    private object? GetOriginalValue(string propertyName)
    {
        var property = _propertyCache.GetOrAdd(propertyName, name =>
            typeof(TDto).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
            ?? throw new InvalidOperationException(
                $"Property '{typeof(TDto).Name}.{name}' not found."));
        return property.GetValue(_original);
    }
}
