using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.App.IServices;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;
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
    NamableIdEntityControllerBase<IIlsDbDataContext, Lesson, Guid>.CrudWithRepo<LessonDto>,
    ILessonService
{
    protected readonly RoleManager<AppRole> RoleManager;
    protected readonly UserManager<AppUser> UserManager;

    protected ILessonService LessonService => this;

    public LessonController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext, RoleManager<AppRole> roleManager, UserManager<AppUser> userManager) :
        base(outres, dbDataContext)
    {
        RoleManager = roleManager;
        UserManager = userManager;
    }

    [HttpPost]
    public async Task<ActionResult<IRunResult<LessonDto[]>>> GetByUserId(IdRequest<Guid> request)
        => Outres.FromOutres(await LessonService.GetByUserId(request));

    async Task<IRunResult<LessonDto[]>> ILessonService.GetByUserId(IdRequest<Guid> request)
    {
        var id = request.Id;

        var appUser = await UserManager.FindByIdAsync(id.ToString());
        if (appUser is null) return NotFoundOutres.WithMessage<LessonDto[]>("Could not find user by id.");

        var isAdmin = await UserManager.IsInRoleAsync(appUser, AppRole.Administrator);
        if (isAdmin) return await LessonService.RetrieveAll();

        var query = DbDataContext.DbEntity<Lesson>().AsDbDataQueryable();

        var isTeacher = await UserManager.IsInRoleAsync(appUser, AppRole.Teacher);
        if (isTeacher)
        {
            var appPerson = appUser.Person;
            if (appPerson is null) return FailureOutres.WithMessage<LessonDto[]>("User does not have associated person entity.");

            query = query.Where(lesson => lesson.Teachers.Any(teacher => teacher.Id == appPerson.Id)
                                       || lesson.OwnerId == appPerson.Id);
        }

        var isStudent = await UserManager.IsInRoleAsync(appUser, AppRole.Student);
        if (isStudent)
        {
            var appPerson = appUser.Person;
            if (appPerson is null) return FailureOutres.WithMessage<LessonDto[]>("User does not have associated person entity.");

            query = query.Where(lesson => lesson.Students.Any(student => student.Id == appPerson.Id)
                                       || lesson.OwnerId == appPerson.Id);
        }

        var lessons = await query.ToArrayAsync();

        var dtos = new LessonDto[lessons.Length];
        for (int index = 0; index < lessons.Length; index++)
        {
            var lesson = lessons[index];
            dtos[index] = await this.ToDtoAsync(lesson);
        }

        return SuccessOutres.WithValue(dtos);
    }
}