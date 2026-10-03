using Shyryi.App.Base.Commands;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class DeleteHandler<TContext, TEntity, TDto, TId> :
    ICommandHandler<EntityCommand<TDto, TId>.Delete, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> RetrievingRepo { get; }
    protected IEntityRepo<TContext>.Deleting.Delete<TEntity> DeletingRepo { get; }

    public DeleteHandler(IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> retrievingRepo,
                         IEntityRepo<TContext>.Deleting.Delete<TEntity> deletingRepo)
    {
        RetrievingRepo = retrievingRepo;
        DeletingRepo = deletingRepo;
    }

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.Delete command, CancellationToken cancellationToken)
    {
        var dto = command.Data;

        var entityResult = await RetrievingRepo.RetrieveByIdAsync(dto.Id);

        if (entityResult.IsFailed()) return entityResult;

        var entity = entityResult.Value!;

        var result = await DeletingRepo.DeleteAsync(entity);

        return result;
    }
}
