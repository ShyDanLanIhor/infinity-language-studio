using System.Collections.Concurrent;
using System.Reflection;
using Shyryi.Extras.Castle.Interceptors;
using Shyryi.UI.MVVM.Base;

namespace Shyryi.UI.MVVM.Infra.Nodes;

public sealed class DtoChangeTrackingNode<TDto> :
    InterceptorChainNode,
    IDtoChangeTracker<TDto>
    where TDto : class, new()
{
    private static readonly ConcurrentDictionary<string, PropertyInfo?> _propertyCache = new();

    private readonly TDto _original;
    private readonly HashSet<string> _dirtyProperties = new();

    public DtoChangeTrackingNode(TDto original, IInterceptorNode? next = null) : base(next)
    {
        _original = original;
    }

    public bool IsDirty => _dirtyProperties.Count > 0;

    public IReadOnlyCollection<string> DirtyProperties => _dirtyProperties;

    public bool IsPropertyDirty(string propertyName) => _dirtyProperties.Contains(propertyName);

    public void AcceptChanges() => _dirtyProperties.Clear();

    protected override void DoHandle(InvocationContext context, Action next)
    {
        next();

        if (context.MemberKind != MemberKind.PropertySetter) return;

        var propertyName = context.MemberName;
        var property = _propertyCache.GetOrAdd(propertyName,
            name => typeof(TDto).GetProperty(name, BindingFlags.Public | BindingFlags.Instance));
        if (property is null) return;

        var newValue = context.GetNewValue<object?>();
        var originalValue = property.GetValue(_original);

        if (Equals(originalValue, newValue))
            _dirtyProperties.Remove(propertyName);
        else
            _dirtyProperties.Add(propertyName);
    }
}
