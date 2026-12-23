using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using Microsoft.AspNetCore.Identity;
using Shyryi.Infra.Base.Services;
using Shyryi.Shared.Base.Utils;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Services;

public class AppUserInjectionService :
    InjectionService<AppUser, AppUserDto>
{
    protected readonly UserManager<AppUser> UserManager;

    public AppUserInjectionService(UserManager<AppUser> userManager)
    {
        UserManager = userManager;
    }

    public override async ValueTask InjectDtoAsync(AppUserDto dto, AppUser entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        await base.InjectDtoAsync(dto, entity, injectionRequest);

        dto.IsRolesLoaded = true;
        dto.Roles = await UserManager.GetRolesAsync(entity);
    }
}
