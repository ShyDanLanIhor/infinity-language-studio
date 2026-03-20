namespace Shyryi.Extras.Castle.Interceptors.Scopes;

public readonly struct MethodScope
{
    private readonly List<InterceptorRule> _rules;
    private readonly Predicate<InvocationContext> _baseMatch;

    internal MethodScope(List<InterceptorRule> rules, Predicate<InvocationContext> baseMatch)
    {
        _rules = rules;
        _baseMatch = baseMatch;
    }

    public readonly MethodScope OnInvoke(InterceptorHandler handler)
    {
        var baseMatch = _baseMatch;
        _rules.Add(new InterceptorRule(
            ctx => ctx.MemberKind == MemberKind.Method && baseMatch(ctx),
            handler));
        return this;
    }

    public readonly MethodScope Use(InterceptorHandler handler) => OnInvoke(handler);

    public readonly MethodScope OnInvoke(IInterceptorNode node) => OnInvoke(node.Handle);

    public readonly MethodScope Use(IInterceptorNode node) => OnInvoke(node.Handle);
}
