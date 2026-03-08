using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Shared.Base.Entities.Requests;

public sealed class PredicateRequest<TEntity>
{
    public PredicateRequest() { }

    [SetsRequiredMembers]
    public PredicateRequest(Func<TEntity, bool> predicate)
    {
        Predicate = predicate;
    }

    public required Func<TEntity, bool> Predicate { get; set; }
}
