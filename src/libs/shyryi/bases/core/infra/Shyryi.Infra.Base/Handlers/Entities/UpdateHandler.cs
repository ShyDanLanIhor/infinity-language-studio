using Shyryi.Shared.Base.Commands;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class UpdateHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    ICommandHandler<EntityCommand<TDto, TId>.Update, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> RetrievingRepo { get; }
    protected IEntityRepo<TContext>.Updating<TEntity>.Update UpdatingRepo { get; }
    protected IEntityValidator<TEntity> Validator { get; }

    public UpdateHandler(IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> retrievingRepo,
                         IEntityRepo<TContext>.Updating<TEntity>.Update updatingRepo,
                         IEntityValidator<TEntity> validator,
                         TContext dbDataContext,
                         IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        RetrievingRepo = retrievingRepo;
        UpdatingRepo = updatingRepo;
        Validator = validator;
    }

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.Update command, CancellationToken cancellationToken)
    {
        var dto = command.Data;

        var entityResult = await RetrievingRepo.RetrieveByIdAsync(dto.Id);

        if (entityResult.IsFailed()) return entityResult;

        var entity = entityResult.Value!;

        await InjectionService.InjectEntityAsync(entity, dto, GetDefaultInjectionRequest(new[] { nameof(entity.Id) }));

        var validationResult = Validator.Validate(entity);

        if (validationResult.IsFailed()) return validationResult;

        var result = await UpdatingRepo.UpdateAsync(entity);

        return result;
    }
}
