namespace Shyryi.Extras.Castle.Interceptors;

internal readonly record struct InterceptorRule(
    Predicate<InvocationContext> Matches,
    InterceptorHandler Handler);
