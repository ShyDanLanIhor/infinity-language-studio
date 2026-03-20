using System.Linq.Expressions;
using System.Reflection;
using Shyryi.Extras.Castle.Interceptors.Scopes;

namespace Shyryi.Extras.Castle.Interceptors;

public sealed class InterceptorBuilder<TTarget>
{
    internal readonly List<InterceptorRule> Rules = new();

    public AnyScope Any() => new AnyScope(Rules);

    public PropertyScope AnyProperty() => new PropertyScope(Rules, _ => true);

    public PropertyScope PropertyAssignableTo<TProperty>()
    {
        var target = typeof(TProperty);
        return new PropertyScope(Rules, ctx =>
            ctx.PropertyType is not null && target.IsAssignableFrom(ctx.PropertyType));
    }

    public PropertyScope Property<TProperty>(Expression<Func<TTarget, TProperty>> selector)
    {
        if (selector.Body is not MemberExpression member || member.Member is not PropertyInfo property)
            throw new ArgumentException(
                $"Expression must select a property of {typeof(TTarget).Name}.",
                nameof(selector));

        var getter = property.GetGetMethod(nonPublic: true);
        var setter = property.GetSetMethod(nonPublic: true);

        return new PropertyScope(Rules, ctx =>
        {
            var method = ctx.Invocation.Method;
            return (getter is not null && MethodsMatch(method, getter))
                || (setter is not null && MethodsMatch(method, setter));
        });
    }

    public MethodScope AnyMethod() => new MethodScope(Rules, _ => true);

    public MethodScope Method(Expression<Action<TTarget>> selector) => MethodFrom(selector.Body);

    public MethodScope Method<TResult>(Expression<Func<TTarget, TResult>> selector) => MethodFrom(selector.Body);

    private MethodScope MethodFrom(Expression body)
    {
        if (body is not MethodCallExpression call)
            throw new ArgumentException(
                $"Expression must be a method call on {typeof(TTarget).Name}.",
                nameof(body));

        var method = call.Method;
        return new MethodScope(Rules, ctx => MethodsMatch(ctx.Invocation.Method, method));
    }

    private static bool MethodsMatch(MethodInfo a, MethodInfo b)
    {
        if (a == b) return true;
        if (a.IsGenericMethod && b.IsGenericMethod
            && a.GetGenericMethodDefinition() == b.GetGenericMethodDefinition())
            return true;
        return false;
    }
}
