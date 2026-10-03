using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Infra.Base.Services;

public class EntityValidator<TContext, TEntity> :
    IEntityValidator<TEntity>
    where TContext : IDbDataContext
    where TEntity : class
{
    protected TContext DbDataContext { get; }

    public EntityValidator(TContext dbDataContext)
    {
        DbDataContext = dbDataContext;
    }

    // Validation attributes can only resolve the data context, same as before the handler refactoring.
    protected virtual object? GetValidationService(Type type)
    {
        if (type == typeof(TContext)) return DbDataContext;

        return null;
    }

    public virtual IRunOutcome Validate(TEntity entity)
    {
        if (entity is IValidatableDbEntity validatableEntity)
        {
            var validationContext = new ValidationContext(entity);

            validationContext.InitializeServiceProvider(GetValidationService);

            var validationResults = validatableEntity.Validate(validationContext).ToList();

            if (validationResults.Any())
            {
                var invalidResult = InvalidOutres.Empty();

                invalidResult.ValidationResults = validationResults;

                return invalidResult;
            }
        }

        var result = SuccessOutres.Empty();

        return result;
    }
}
