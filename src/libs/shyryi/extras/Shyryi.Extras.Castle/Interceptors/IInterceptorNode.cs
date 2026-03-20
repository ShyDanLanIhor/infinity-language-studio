namespace Shyryi.Extras.Castle.Interceptors;

public interface IInterceptorNode
{
    void Handle(InvocationContext context, Action next);
}
