using System.Reflection;
using Castle.DynamicProxy;
using Shyryi.Extras.Castle.Interceptors;

namespace Shyryi.Extras.Castle.DtoProxies;

public sealed class DtoProxy<TDto>
    where TDto : class, new()
{
    private static readonly ProxyGenerator _proxyGenerator = new();

    public TDto Original { get; }
    public TDto Draft { get; }
    public IInterceptorNode? Chain { get; }

    public DtoProxy(TDto original, IInterceptorNode? chain = null)
    {
        ArgumentNullException.ThrowIfNull(original);

        Original = original;
        Chain = chain;

        var target = CloneProperties(original);
        var interceptor = new ConfigurableInterceptor<TDto>(cfg =>
        {
            if (chain is not null)
                cfg.AnyMethod().OnInvoke(chain);
        });

        Draft = (TDto)_proxyGenerator.CreateClassProxyWithTarget(typeof(TDto), target, interceptor);
    }

    public T? FindNode<T>() where T : class
    {
        var node = Chain;
        while (node is not null)
        {
            if (node is T matched) return matched;
            if (node is InterceptorChainNode chainNode)
                node = chainNode.Next;
            else
                break;
        }
        return null;
    }

    private static TDto CloneProperties(TDto source)
    {
        var clone = new TDto();
        foreach (var property in typeof(TDto).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.CanRead && property.SetMethod is not null)
                property.SetValue(clone, property.GetValue(source));
        }
        return clone;
    }
}
