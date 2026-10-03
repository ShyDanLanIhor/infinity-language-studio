using InfinityLanguageStudio.Main.Infra.Dtos;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class AppUserController :
    ProvidedNameIdEntityControllerBase<AppUserDto, Guid>
{
    public AppUserController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }
}
