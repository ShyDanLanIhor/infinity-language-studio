using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.Infra.Base.IServices;

public interface IEntityValidator<TEntity>
    where TEntity : class
{
    public IRunOutcome Validate(TEntity entity);
}
