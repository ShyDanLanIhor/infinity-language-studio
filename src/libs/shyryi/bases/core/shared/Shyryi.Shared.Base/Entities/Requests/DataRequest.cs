using System.Diagnostics.CodeAnalysis;

namespace Shyryi.Shared.Base.Entities.Requests;

public static class DataRequest
{
    public static DataRequest<TData> NewGeneric<TData>(TData data)
    {
        return new DataRequest<TData>(data);
    }
}

public sealed class DataRequest<TData>
{
    public DataRequest() { }

    [SetsRequiredMembers]
    public DataRequest(TData entity)
    {
        Data = entity;
    }

    public required TData Data { get; set; }
}