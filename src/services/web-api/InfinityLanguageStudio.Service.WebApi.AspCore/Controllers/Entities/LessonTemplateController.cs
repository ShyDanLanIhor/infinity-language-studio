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
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamedIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Teacher, AppRole.Administrator])]
public class LessonTemplateController :
    NamedIdEntityControllerBase<IIlsDbDataContext, LessonTemplate, Guid>.CrudWithRepo<LessonTemplateDto>,
    ILessonTemplateService
{
    protected readonly RoleManager<AppRole> RoleManager;
    protected readonly UserManager<AppUser> UserManager;

    protected ILessonTemplateService LessonTemplateService => this;

    public LessonTemplateController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext, RoleManager<AppRole> roleManager, UserManager<AppUser> userManager) :
        base(outres, dbDataContext)
    {
        RoleManager = roleManager;
        UserManager = userManager;
    }

    [HttpPost]
    public async Task<ActionResult<IRunResult<LessonTemplateDto[]>>> GetByUserId(IdRequest<Guid> request)
        => Outres.FromOutres(await LessonTemplateService.GetByUserId(request));

    async Task<IRunResult<LessonTemplateDto[]>> ILessonTemplateService.GetByUserId(IdRequest<Guid> request)
    {
        var id = request.Id;

        var appUser = await UserManager.FindByIdAsync(id.ToString());
        if (appUser is null) return NotFoundOutres.WithMessage<LessonTemplateDto[]>("Could not find user by id.");

        var isAdmin = await UserManager.IsInRoleAsync(appUser, AppRole.Administrator);
        if (isAdmin) return await LessonTemplateService.RetrieveAll();

        var query = DbDataContext.DbEntity<LessonTemplate>().AsDbDataQueryable();

        var isTeacher = await UserManager.IsInRoleAsync(appUser, AppRole.Teacher);
        if (isTeacher)
        {
            var appPerson = appUser.Person;
            if (appPerson is null) return FailureOutres.WithMessage<LessonTemplateDto[]>("User does not have associated person entity.");

            query = query.Where(lesson => lesson.DefaultTeachers.Any(teacher => teacher.Id == appPerson.Id)
                                       || lesson.OwnerId == appPerson.Id);
        }

        var isStudent = await UserManager.IsInRoleAsync(appUser, AppRole.Student);
        if (isStudent)
        {
            var appPerson = appUser.Person;
            if (appPerson is null) return FailureOutres.WithMessage<LessonTemplateDto[]>("User does not have associated person entity.");

            query = query.Where(lesson => lesson.DefaultStudents.Any(student => student.Id == appPerson.Id)
                                       || lesson.OwnerId == appPerson.Id);
        }

        var lessonTemplates = await query.ToArrayAsync();

        var dtos = new LessonTemplateDto[lessonTemplates.Length];
        for (int index = 0; index < lessonTemplates.Length; index++)
        {
            var lessonTemplate = lessonTemplates[index];
            dtos[index] = await this.ToDtoAsync(lessonTemplate);
        }

        return SuccessOutres.WithValue(dtos);
    }
}