namespace Shyryi.Extras.Mediator.Interfaces;

// A command that leaves the same state however many times it runs (update, upsert, delete by id),
// so a transport may repeat it, e.g. after a lost response.
public interface IIdempotentCommand<TResponse> :
    ICommand<TResponse>
{
}
