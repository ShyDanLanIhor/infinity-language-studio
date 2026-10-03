using Shyryi.Extras.Mediator.Interfaces;
using System.Collections.Concurrent;

namespace Shyryi.Extras.Mediator.Impl;

public class Sender :
    ISender
{
    private readonly IServiceProvider _serviceProvider;

    public Sender(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var wrapper = WrapperCache<TResponse>.Wrappers.GetOrAdd(request.GetType(), static requestType =>
        {
            var wrapperType = typeof(RequestHandlerWrapper<,>).MakeGenericType(requestType, typeof(TResponse));

            return (RequestHandlerWrapper<TResponse>)Activator.CreateInstance(wrapperType)!;
        });

        return wrapper.Handle(request, _serviceProvider, cancellationToken);
    }

    // Reflection runs once per request type; every later Send goes through the cached closed wrapper.
    private static class WrapperCache<TResponse>
    {
        public static readonly ConcurrentDictionary<Type, RequestHandlerWrapper<TResponse>> Wrappers = new();
    }
}
