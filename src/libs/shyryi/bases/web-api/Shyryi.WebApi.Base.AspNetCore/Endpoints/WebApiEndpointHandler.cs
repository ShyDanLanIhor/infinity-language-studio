using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Endpoints;

internal interface IWebApiEndpointHandler
{
    public Delegate CreateDelegate(bool hasBody);
}

// Closed per contract method at startup. The typed delegates let minimal APIs bind the body and describe it in OpenAPI.
internal sealed class WebApiEndpointHandler<TRequest, TResponse> :
    IWebApiEndpointHandler
    where TRequest : IRequest<TResponse>
    where TResponse : IRunOutcome
{
    public Delegate CreateDelegate(bool hasBody)
    {
        if (hasBody) return HandleWithBody;

        return HandleWithoutBody;
    }

    private static async Task<IResult> HandleWithBody([FromBody] TRequest request,
                                                      [FromServices] ISender sender,
                                                      [FromServices] IOutresActionResultProvider outres,
                                                      CancellationToken cancellationToken)
        => ToResult(outres, await sender.Send(request, cancellationToken));

    // GET: the request has no members, so it is created here instead of being read from a body.
    private static async Task<IResult> HandleWithoutBody([FromServices] ISender sender,
                                                         [FromServices] IOutresActionResultProvider outres,
                                                         CancellationToken cancellationToken)
        => ToResult(outres, await sender.Send(Activator.CreateInstance<TRequest>(), cancellationToken));

    // Same status codes and body as the Outres results of the MVC controllers.
    private static IResult ToResult(IOutresActionResultProvider outres, TResponse response)
    {
        var result = outres.FromOutres(response);

        return Results.Json(result.Value, statusCode: result.StatusCode);
    }
}
