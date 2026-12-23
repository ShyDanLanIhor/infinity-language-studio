namespace Shyryi.Shared.Base.IServices;

// Marks a Web API contract. Every method is one endpoint, read from its shape:
//   Task<TResponse> Name(TRequest request, CancellationToken cancellationToken = default), where TRequest : IRequest<TResponse>.
// The route is "{service}/{method}" in kebab case (ILessonTemplateService.GetByUserId -> "lesson-template/get-by-user-id"),
// the request record is the JSON body and the verb follows from the request type: GET for a query without members,
// PATCH for an IPatchCommand, PUT for any other IIdempotentCommand and POST for everything else.
public interface IWebApiService
{
}
