namespace Shyryi.Extras.Mediator.Interfaces;

public interface ICommandHandler<in TCommand, TResponse> :
    IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
