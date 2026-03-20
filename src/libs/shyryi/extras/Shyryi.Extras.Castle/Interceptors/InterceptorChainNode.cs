namespace Shyryi.Extras.Castle.Interceptors;

public abstract class InterceptorChainNode :
    IInterceptorNode
{
    public IInterceptorNode? Next { get; }

    protected InterceptorChainNode(IInterceptorNode? next = null)
    {
        Next = next;
    }

    public void Handle(InvocationContext context, Action pipelineNext)
    {
        DoHandle(context, () =>
        {
            if (Next is not null) Next.Handle(context, pipelineNext);
            else pipelineNext();
        });
    }

    protected abstract void DoHandle(InvocationContext context, Action next);
}
