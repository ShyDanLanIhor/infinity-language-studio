using Shyryi.Shared.Base.Commands;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class DeleteByIdHandler<TContext, TEntity, TDto, TId> :
    ICommandHandler<EntityCommand<TDto, TId>.DeleteById, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    protected IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId> Repo { get; }

    public DeleteByIdHandler(IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId> repo)
    {
        Repo = repo;
    }

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.DeleteById command, CancellationToken cancellationToken)
        => await Repo.DeleteByIdAsync(command.Id);
}
