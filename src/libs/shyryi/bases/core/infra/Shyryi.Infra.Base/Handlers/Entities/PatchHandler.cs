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
using System.Text.Json;

namespace Shyryi.Infra.Base.Handlers.Entities;

// Update of the patched properties only: the stored state is read as a DTO, the patch is applied on top of it,
// and the result goes through the same injection, validation and update as EntityCommand.Update.
public class PatchHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    ICommandHandler<EntityCommand<TDto, TId>.Patch, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class, IIdentifiable<TId>
    where TId : notnull
{
    protected IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> RetrievingRepo { get; }
    protected IEntityRepo<TContext>.Updating<TEntity>.Update UpdatingRepo { get; }
    protected IEntityValidator<TEntity> Validator { get; }

    public PatchHandler(IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId> retrievingRepo,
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

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.Patch command, CancellationToken cancellationToken)
    {
        if (command.Data is not { IsSpecified: true }) return FailureOutres.WithMessage("The patch is empty.");

        var entityResult = await RetrievingRepo.RetrieveByIdAsync(command.Id);

        if (entityResult.IsFailed()) return entityResult;

        var entity = entityResult.Value!;

        var dto = await InjectionService.ToDtoAsync(entity, GetDefaultInjectionRequest());

        try
        {
            command.Data.ApplyTo(dto);
        }
        catch (JsonException ex)
        {
            return FailureOutres.WithMessage($"The patch cannot be applied: {ex.Message}");
        }

        // The id names the entity, so a patch cannot move it to another one.
        if (!EqualityComparer<TId>.Default.Equals(dto.Id, command.Id)) return FailureOutres.WithMessage("The patch cannot change the id.");

        await InjectionService.InjectEntityAsync(entity, dto, GetDefaultInjectionRequest(new[] { nameof(entity.Id) }));

        var validationResult = Validator.Validate(entity);

        if (validationResult.IsFailed()) return validationResult;

        var result = await UpdatingRepo.UpdateAsync(entity);

        return result;
    }
}
