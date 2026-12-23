using Shyryi.Extras.Mediator.Interfaces;

namespace Shyryi.UI.MVVM.Tests.Fakes;

// Records every request and answers with the handler registered for its type.
public sealed class FakeSender :
    ISender
{
    private readonly Dictionary<Type, Func<object, object>> _handlers = new();

    public List<object> Sent { get; } = new();

    public FakeSender On<TRequest, TResponse>(Func<TRequest, TResponse> handle)
        where TRequest : IRequest<TResponse>
    {
        _handlers[typeof(TRequest)] = request => handle((TRequest)request)!;

        return this;
    }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        Sent.Add(request);

        if (!_handlers.TryGetValue(request.GetType(), out var handle))
            throw new InvalidOperationException($"No fake response for {request.GetType()}.");

        return Task.FromResult((TResponse)handle(request));
    }
}
