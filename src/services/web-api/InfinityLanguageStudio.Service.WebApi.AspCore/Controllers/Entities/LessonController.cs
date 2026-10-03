using InfinityLanguageStudio.Main.App.Queries;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Teacher, AppRole.Administrator])]
[ServiceProxyEndpointSettings(Roles = [AppRole.Student, AppRole.Teacher, AppRole.Administrator],
    ControllerMethods =
    [
        nameof(RetrieveAll),
        nameof(RetrieveById),
        nameof(RetrieveByIds),
        nameof(RetrieveAsIdsAll),
        nameof(RetrieveAsNamableIdInfoAll),
        nameof(RetrieveAsNamableIdInfoById),
        nameof(RetrieveAsNamableIdInfoByIds),
    ]
)]
public class LessonController :
    NamableIdEntityControllerBase<LessonDto, Guid>
{
    public LessonController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpPost]
    [AllowAnonymous]
    public Task<ActionResult<IRunResult<LessonDto[]>>> GetByUserId(IdRequest<Guid> request)
        => SendAsync(new LessonQuery.GetByUserId(request.Id));
}
