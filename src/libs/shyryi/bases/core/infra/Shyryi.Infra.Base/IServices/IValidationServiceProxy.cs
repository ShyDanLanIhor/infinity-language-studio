using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Shyryi.Infra.Base.IServices;

public interface IValidationServiceProxy<TContext, TEntity> :
    IDbServiceBase<TContext>
    where TContext : IDbDataContext
    where TEntity : class
{
    public IRunOutcome Validate(TEntity entity)
    {
        if (entity is IValidatableDbEntity validatableEntity)
        {
            var validationContext = new ValidationContext(entity);

            validationContext.InitializeServiceProvider(ServiceProvider);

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
