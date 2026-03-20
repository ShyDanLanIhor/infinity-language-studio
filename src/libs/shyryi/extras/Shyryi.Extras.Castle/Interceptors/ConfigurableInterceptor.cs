using Castle.DynamicProxy;

namespace Shyryi.Extras.Castle.Interceptors;

public sealed class ConfigurableInterceptor<TTarget> : IInterceptor
{
    private readonly InterceptorRule[] _rules;

    public ConfigurableInterceptor(Action<InterceptorBuilder<TTarget>> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        var builder = new InterceptorBuilder<TTarget>();
        configure(builder);
        _rules = builder.Rules.ToArray();
    }

    public void Intercept(IInvocation invocation)
    {
        var context = new InvocationContext(invocation);

        List<InterceptorHandler>? matched = null;
        for (int i = 0; i < _rules.Length; i++)
        {
            if (_rules[i].Matches(context))
            {
                matched ??= new List<InterceptorHandler>();
                matched.Add(_rules[i].Handler);
            }
        }

        if (matched is null)
        {
            invocation.Proceed();
            return;
        }

        var index = 0;
        void Next()
        {
            if (index >= matched.Count)
            {
                invocation.Proceed();
                return;
            }
            var handler = matched[index++];
            handler(context, Next);
        }

        Next();
    }
}
