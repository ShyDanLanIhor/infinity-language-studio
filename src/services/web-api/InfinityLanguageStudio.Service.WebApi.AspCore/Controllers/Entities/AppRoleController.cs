using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Infra.IServices;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.IdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Administrator])]
public class AppRoleController :
    IdEntityControllerBase<IIlsDbDataContext, AppRole, Guid>.CrudWithRepo<AppRoleDto>,
    IAppRoleService
{
    public AppRoleController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
