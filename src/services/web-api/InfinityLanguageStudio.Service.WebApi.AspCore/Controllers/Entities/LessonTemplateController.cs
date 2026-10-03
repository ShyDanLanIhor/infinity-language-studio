using InfinityLanguageStudio.Main.App.Queries;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Teacher, AppRole.Administrator])]
public class LessonTemplateController :
    NamedIdEntityControllerBase<LessonTemplateDto, Guid>
{
    public LessonTemplateController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpPost]
    public Task<ActionResult<IRunResult<LessonTemplateDto[]>>> GetByUserId(IdRequest<Guid> request)
        => SendAsync(new LessonTemplateQuery.GetByUserId(request.Id));
}
