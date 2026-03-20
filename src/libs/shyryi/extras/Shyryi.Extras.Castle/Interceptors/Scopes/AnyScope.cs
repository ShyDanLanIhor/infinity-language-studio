namespace Shyryi.Extras.Castle.Interceptors.Scopes;

public readonly struct AnyScope
{
    private readonly List<InterceptorRule> _rules;

    internal AnyScope(List<InterceptorRule> rules)
    {
        _rules = rules;
    }

    public readonly AnyScope Use(InterceptorHandler handler)
    {
        _rules.Add(new InterceptorRule(_ => true, handler));
        return this;
    }

    public readonly AnyScope Use(IInterceptorNode node) => Use(node.Handle);
}
