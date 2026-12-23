using Shyryi.Shared.Base.Enums;
using System.Reflection;

namespace Shyryi.Shared.Base.Entities.Infos;

// One endpoint of a Web API contract, e.g. ILessonService.GetByUserId -> POST "lesson/get-by-user-id".
public sealed record WebApiOperationInfo(Type ServiceType,
                                         MethodInfo Method,
                                         WebApiVerb Verb,
                                         string ServiceRoute,
                                         string MethodRoute,
                                         Type RequestType,
                                         Type ResponseType)
{
    public string Route => $"{ServiceRoute}/{MethodRoute}";

    // Only queries without members are GET, so there is never anything to put into a GET body.
    public bool HasBody => Verb != WebApiVerb.Get;
}
