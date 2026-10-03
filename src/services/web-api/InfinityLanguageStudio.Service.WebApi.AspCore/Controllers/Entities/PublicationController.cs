using InfinityLanguageStudio.Main.App.Queries;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Administrator])]
public class PublicationController :
    NamableIdEntityControllerBase<PublicationDto, Guid>
{
    public PublicationController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<ActionResult<IRunResult<PublicationDto[]>>> GetAllPublished()
        => SendAsync(new PublicationQuery.GetAllPublished());
}
