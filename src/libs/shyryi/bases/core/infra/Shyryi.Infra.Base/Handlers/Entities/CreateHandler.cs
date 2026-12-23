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

public class CreateHandler<TContext, TEntity, TDto, TId> :
    EntityHandlerBase<TContext, TEntity, TDto>,
    ICommandHandler<EntityCommand<TDto, TId>.Create, IRunOutcome>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity, IIdentifiable<TId>
    where TDto : class
    where TId : notnull
{
    protected IEntityRepo<TContext>.Creating<TEntity>.Create Repo { get; }
    protected IEntityValidator<TEntity> Validator { get; }

    public CreateHandler(IEntityRepo<TContext>.Creating<TEntity>.Create repo,
                         IEntityValidator<TEntity> validator,
                         TContext dbDataContext,
                         IInjectionService<TEntity, TDto> injectionService) :
        base(dbDataContext, injectionService)
    {
        Repo = repo;
        Validator = validator;
    }

    public virtual async Task<IRunOutcome> Handle(EntityCommand<TDto, TId>.Create command, CancellationToken cancellationToken)
    {
        var dto = command.Data;

        var entity = await InjectionService.ToEntityAsync(dto, GetDefaultInjectionRequest());

        if (entity is null)
        {
            return FailureOutres.WithMessage("Failed to create entity from DTO.");
        }

        var validationResult = Validator.Validate(entity);

        if (validationResult.IsFailed()) return validationResult;

        var result = await Repo.CreateAsync(entity);

        return result;
    }
}
