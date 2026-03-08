using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Shared.Base.Attributes.Assemblers;

public class AssemblerOfAttribute<TEntity> :
    AssemblerAttribute
    where TEntity : IDbEntity
{
    public override Type EntityType => typeof(TEntity);
}
