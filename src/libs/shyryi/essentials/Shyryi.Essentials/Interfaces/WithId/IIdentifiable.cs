namespace Shyryi.Essentials.Interfaces.WithId;

public interface IIdentifiable<TId> :
    IIdentifiable
{
    public TId Id { get; set; }

    object? IIdentifiable.GetIdAsObject() => Id;
}

public interface IIdentifiable
{
    public object? GetIdAsObject();
}
