using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class LearningGroupController :
    NamedIdEntityControllerBase<LearningGroupDto, Guid>
{
    public LearningGroupController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }
}
