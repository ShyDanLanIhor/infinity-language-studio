namespace Shyryi.Extras.Castle.Interceptors.Scopes;

public readonly struct PropertyScope
{
    private readonly List<InterceptorRule> _rules;
    private readonly Predicate<InvocationContext> _baseMatch;

    internal PropertyScope(List<InterceptorRule> rules, Predicate<InvocationContext> baseMatch)
    {
        _rules = rules;
        _baseMatch = baseMatch;
    }

    public readonly PropertyScope OnGet(InterceptorHandler handler)
    {
        var baseMatch = _baseMatch;
        _rules.Add(new InterceptorRule(
            ctx => ctx.MemberKind == MemberKind.PropertyGetter && baseMatch(ctx),
            handler));
        return this;
    }

    public readonly PropertyScope OnSet(InterceptorHandler handler)
    {
        var baseMatch = _baseMatch;
        _rules.Add(new InterceptorRule(
            ctx => ctx.MemberKind == MemberKind.PropertySetter && baseMatch(ctx),
            handler));
        return this;
    }

    public readonly PropertyScope Use(InterceptorHandler handler)
    {
        var baseMatch = _baseMatch;
        _rules.Add(new InterceptorRule(
            ctx => (ctx.MemberKind == MemberKind.PropertyGetter || ctx.MemberKind == MemberKind.PropertySetter)
                && baseMatch(ctx),
            handler));
        return this;
    }

    public readonly PropertyScope OnGet(IInterceptorNode node) => OnGet(node.Handle);

    public readonly PropertyScope OnSet(IInterceptorNode node) => OnSet(node.Handle);

    public readonly PropertyScope Use(IInterceptorNode node) => Use(node.Handle);
}
