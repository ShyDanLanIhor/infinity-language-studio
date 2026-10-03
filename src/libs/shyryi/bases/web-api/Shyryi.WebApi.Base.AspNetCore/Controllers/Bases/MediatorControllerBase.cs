using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;

[Route("[controller]/[action]")]
[ApiController]
public abstract class MediatorControllerBase :
    OutresControllerBase
{
    protected ISender Sender { get; }

    protected MediatorControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres)
    {
        Sender = sender;
    }

    protected async Task<ActionResult<TResult>> SendAsync<TResult>(IRequest<TResult> request)
        where TResult : IRunOutcome
        => Outres.FromOutres(await Sender.Send(request, HttpContext.RequestAborted));
}
