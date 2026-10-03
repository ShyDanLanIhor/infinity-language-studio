namespace Shyryi.WebApi.Base.AspNetCore.Attributes;

// Marks an entity controller action with the open request it sends, so the convention can check its handler is registered.
[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
public class EntityRequestAttribute :
    Attribute
{
    // Open request type, e.g. typeof(EntityQuery<,>.RetrieveAll) or typeof(EntityQuery<,>.RetrieveInfoAll<>).
    public Type RequestType { get; }

    // Open info type for info requests, e.g. typeof(NamedIdInfo<>) or typeof(NamedEnumedIdInfo<,>).
    public Type? InfoType { get; set; }

    public EntityRequestAttribute(Type requestType)
    {
        RequestType = requestType;
    }

    // Controller generic arguments are <TDto, TId> or <TDto, TId, TEnum>; info types take the ones after TDto.
    public Type CloseRequestType(Type controllerType)
    {
        var controllerArguments = controllerType.GetGenericArguments();

        var requestArguments = controllerArguments.Take(2).ToList();

        if (InfoType is not null)
        {
            var infoArguments = controllerArguments.Skip(1)
                                                   .Take(InfoType.GetGenericArguments().Length)
                                                   .ToArray();

            requestArguments.Add(InfoType.MakeGenericType(infoArguments));
        }

        return RequestType.MakeGenericType(requestArguments.ToArray());
    }
}
