namespace Shyryi.Shared.Base.Attributes.Validations;

public class ValidatorOfAttribute<TEntity> :
    ValidatorAttribute
{
    public override Type EntityType => typeof(TEntity);
}
