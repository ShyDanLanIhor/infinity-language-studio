using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Queries;
using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class AppPersonController :
    PersonNamingIdEntityControllerBase<AppPersonDto, Guid>
{
    public AppPersonController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    // Declared as IEnumerable for API compatibility, while the query returns a List.
    [HttpPost]
    public async Task<ActionResult<IRunResult<IEnumerable<AppPersonDto>>>> GetByRole([FromBody] DataRequest<string> request)
        => Outres.FromOutres(await Sender.Send(new AppPersonQuery.GetByRole(request.Data), HttpContext.RequestAborted));

    [HttpPost]
    public Task<ActionResult<IRunResult<AppPersonDto>>> GetByUserId([FromBody] IdRequest<Guid> request)
        => SendAsync(new AppPersonQuery.GetByUserId(request.Id));
}
