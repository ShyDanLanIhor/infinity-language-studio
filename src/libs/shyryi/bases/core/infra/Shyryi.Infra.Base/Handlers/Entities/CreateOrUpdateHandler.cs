using Shyryi.Shared.Base.Commands;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.Handlers.Entities;

public class CreateOrUpdateHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    ICommandHandler<EntityCommand<TDto, TId>.CreateOrUpdate, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> RetrievingRepo { get; }
    protected IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate CreatingOrUpdatingRepo { get; }
    protected IEntityValidator<TEntity> Validator { get; }

    public CreateOrUpdateHandler(IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> retrievingRepo,
                                 IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate creatingOrUpdatingRepo,
                                 IEntityValidator<TEntity> validator,
                                 TContext dbDataContext,
                                 IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        RetrievingRepo = retrievingRepo;
        CreatingOrUpdatingRepo = creatingOrUpdatingRepo;
        Validator = validator;
    }

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.CreateOrUpdate command, CancellationToken cancellationToken)
    {
        var dto = command.Data;

        var entity = (TEntity?)null;

        var entityResult = await RetrievingRepo.RetrieveByIdAsync(dto.Id);

        if (entityResult is NotFoundOutres)
        {
            entity = await InjectionService.ToEntityAsync(dto, GetDefaultInjectionRequest());
        }
        else if (entityResult.IsFailed())
        {
            return entityResult;
        }
        else
        {
            entity = entityResult.Value!;

            await InjectionService.InjectEntityAsync(entity, dto, GetDefaultInjectionRequest(new[] { nameof(entity.Id) }));
        }

        if (entity is null) return FailureOutres.WithMessage("Failed to get entity by DTO.");

        var validationResult = Validator.Validate(entity);

        if (validationResult.IsFailed()) return validationResult;

        var result = await CreatingOrUpdatingRepo.CreateOrUpdateAsync(entity);

        return result;
    }
}
