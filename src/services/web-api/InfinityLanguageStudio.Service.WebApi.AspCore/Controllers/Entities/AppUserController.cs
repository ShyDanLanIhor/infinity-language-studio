using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Infra.IServices;
using Microsoft.AspNetCore.Identity;
using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.ProvidedNameIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class AppUserController :
    ProvidedNameIdEntityControllerBase<IIlsDbDataContext, AppUser, Guid>.CrudWithRepo<AppUserDto>,
    IAppUserService
{
    protected readonly UserManager<AppUser> UserManager;

    public AppUserController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext, UserManager<AppUser> userManager) :
        base(outres, dbDataContext)
    {
        UserManager = userManager;
    }

    protected override async ValueTask InjectDtoAsync(AppUserDto dto, AppUser entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        await base.InjectDtoAsync(dto, entity, injectionRequest);

        dto.IsRolesLoaded = true;
        dto.Roles = await UserManager.GetRolesAsync(entity);
    }
}
