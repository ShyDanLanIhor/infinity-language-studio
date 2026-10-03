namespace Shyryi.Extras.Mediator.Interfaces;

// Invariant on purpose: the request type alone must define which handler receives it.
public interface IRequest<TResponse>
{
}
