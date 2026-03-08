using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Shared.Base.Entities.Requests;

public sealed class IdRequest<TId>
{
    public IdRequest() { }

    [SetsRequiredMembers]
    public IdRequest(TId id)
    {
        Id = id;
    }

    public required TId Id { get; set; }
}
