using System.Reflection;
using Castle.DynamicProxy;

namespace Shyryi.Extras.Castle.Interceptors;

public sealed class InvocationContext
{
    public IInvocation Invocation { get; }
    public MemberKind MemberKind { get; }
    public string MemberName { get; }
    public Type? PropertyType { get; }

    internal InvocationContext(IInvocation invocation)
    {
        Invocation = invocation;

        var method = invocation.Method;
        if (method.IsSpecialName && method.Name.StartsWith("get_", StringComparison.Ordinal))
        {
            MemberKind = MemberKind.PropertyGetter;
            MemberName = method.Name.Substring(4);
            PropertyType = method.ReturnType;
        }
        else if (method.IsSpecialName && method.Name.StartsWith("set_", StringComparison.Ordinal))
        {
            MemberKind = MemberKind.PropertySetter;
            MemberName = method.Name.Substring(4);
            var parameters = method.GetParameters();
            PropertyType = parameters[parameters.Length - 1].ParameterType;
        }
        else
        {
            MemberKind = MemberKind.Method;
            MemberName = method.Name;
            PropertyType = null;
        }
    }

    public MethodInfo Method => Invocation.Method;

    public object? Target => Invocation.InvocationTarget;

    public IReadOnlyList<object?> Arguments => Invocation.Arguments;

    public object? ReturnValue
    {
        get => Invocation.ReturnValue;
        set => Invocation.ReturnValue = value;
    }

    public void Proceed() => Invocation.Proceed();

    public T GetReturnValue<T>() => (T)Invocation.ReturnValue!;

    public void SetReturnValue<T>(T value) => Invocation.ReturnValue = value;

    public T GetNewValue<T>() => (T)Invocation.Arguments[Invocation.Arguments.Length - 1]!;

    public void SetNewValue<T>(T value) => Invocation.Arguments[Invocation.Arguments.Length - 1] = value;

    public T GetArgument<T>(int index) => (T)Invocation.Arguments[index]!;

    public void SetArgument<T>(int index, T value) => Invocation.Arguments[index] = value;
}
