using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Shared.Base.Entities.Requests;

public sealed class IdsRequest<TId>
{
    public IdsRequest() { }

    [SetsRequiredMembers]
    public IdsRequest(IEnumerable<TId> ids)
    {
        Ids = ids;
    }

    public required IEnumerable<TId> Ids { get; set; }
}
