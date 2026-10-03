namespace Shyryi.Extras.Mediator.Interfaces;

public interface IQueryHandler<in TQuery, TResponse> :
    IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
