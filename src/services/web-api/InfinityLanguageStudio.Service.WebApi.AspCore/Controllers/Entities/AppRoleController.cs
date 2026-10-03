using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Administrator])]
public class AppRoleController :
    IdEntityControllerBase<AppRoleDto, Guid>
{
    public AppRoleController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }
}
