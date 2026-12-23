namespace Shyryi.Extras.Mediator.Interfaces;

// A command that changes only the parts of a resource it carries (a merge patch): what it leaves out keeps its value.
// Repeating it changes nothing more, so it is idempotent as well.
public interface IPatchCommand<TResponse> :
    IIdempotentCommand<TResponse>
{
}
