using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Infra.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.PersonNamingIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class AppPersonController :
    PersonNamingIdEntityControllerBase<IIlsDbDataContext, AppPerson, Guid>.CrudWithRepo<AppPersonDto>,
    IAppPersonService
{
    protected readonly RoleManager<AppRole> RoleManager;
    protected readonly UserManager<AppUser> UserManager;

    public AppPersonController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext, RoleManager<AppRole> roleManager, UserManager<AppUser> userManager) :
        base(outres, dbDataContext)
    {
        RoleManager = roleManager;
        UserManager = userManager;
    }

    public IAppPersonService AppPersonService => this;

    [HttpPost]
    public async Task<ActionResult<IRunResult<IEnumerable<AppPersonDto>>>> GetByRole([FromBody] DataRequest<string> request)
        => Outres.FromOutres(await AppPersonService.GetByRole(request));

    async Task<IRunResult<List<AppPersonDto>>> IAppPersonService.GetByRole(DataRequest<string> request)
    {
        var roleName = request.Data;

        if (roleName.IsNullOrWhiteSpace()) return InvalidOutres.WithMessage<List<AppPersonDto>>("Role name is required");

        var exists = await RoleManager.RoleExistsAsync(roleName);
        if (!exists) return NotFoundOutres.WithMessage<List<AppPersonDto>>($"Role '{roleName}' does not exist");

        var usersInRole = await UserManager.GetUsersInRoleAsync(roleName);

        var people = usersInRole.Select(user => user.Person!)
                                .ToNotNull().ToArray();

        var dtos = new List<AppPersonDto>(people.Length);
        foreach (var person in people)
        {
            var dto = await this.ToDtoAsync(person);
            dtos.Add(dto);
        }

        return SuccessOutres.WithValue(dtos);
    }

    [HttpPost]
    public async Task<ActionResult<IRunResult<AppPersonDto>>> GetByUserId([FromBody] IdRequest<Guid> request)
        => Outres.FromOutres(await AppPersonService.GetByUserId(request));

    async Task<IRunResult<AppPersonDto>> IAppPersonService.GetByUserId(IdRequest<Guid> request)
    {
        var id = request.Id;

        var entity = await DbDataContext.DbEntity<AppPerson>().FirstOrDefaultAsync(e => e.UserId == id);
        if (entity is null) return NotFoundOutres.WithMessage<AppPersonDto>("Could not find");

        var dto = await this.ToDtoAsync(entity);

        return SuccessOutres.WithValue(dto);
    }
}
