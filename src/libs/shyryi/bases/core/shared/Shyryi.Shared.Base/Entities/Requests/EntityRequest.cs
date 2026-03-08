using Shyryi.Essentials.Interfaces.WithId;
using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Shared.Base.Entities.Requests;

public sealed class EntityRequest<TEntity, IId>
    where TEntity : IIdentifiable<IId>
{
    public EntityRequest() { }

    [SetsRequiredMembers]
    public EntityRequest(TEntity entity)
    {
        Entity = entity;
    }

    public required TEntity Entity { get; set; }
}
