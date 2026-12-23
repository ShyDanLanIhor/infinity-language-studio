using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Queries;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Identity;
using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;

public static class LessonTemplateQueryHandler
{
    public class GetByUserId :
        IQueryHandler<LessonTemplateQuery.GetByUserId, IRunResult<LessonTemplateDto[]>>
    {
        protected readonly IIlsDbDataContext DbDataContext;
        protected readonly UserManager<AppUser> UserManager;
        protected readonly IInjectionService<LessonTemplate, LessonTemplateDto> InjectionService;
        protected readonly ISender Sender;

        public GetByUserId(IIlsDbDataContext dbDataContext, UserManager<AppUser> userManager, IInjectionService<LessonTemplate, LessonTemplateDto> injectionService, ISender sender)
        {
            DbDataContext = dbDataContext;
            UserManager = userManager;
            InjectionService = injectionService;
            Sender = sender;
        }

        public async Task<IRunResult<LessonTemplateDto[]>> Handle(LessonTemplateQuery.GetByUserId query, CancellationToken cancellationToken)
        {
            var id = query.UserId;

            var appUser = await UserManager.FindByIdAsync(id.ToString());
            if (appUser is null) return NotFoundOutres.WithMessage<LessonTemplateDto[]>("Could not find user by id.");

            var isAdmin = await UserManager.IsInRoleAsync(appUser, AppRole.Administrator);
            if (isAdmin) return await Sender.Send(new EntityQuery<LessonTemplateDto, Guid>.RetrieveAll(), cancellationToken);

            var lessonTemplatesQuery = DbDataContext.DbEntity<LessonTemplate>().AsDbDataQueryable();

            var isTeacher = await UserManager.IsInRoleAsync(appUser, AppRole.Teacher);
            if (isTeacher)
            {
                var appPerson = appUser.Person;
                if (appPerson is null) return FailureOutres.WithMessage<LessonTemplateDto[]>("User does not have associated person entity.");

                lessonTemplatesQuery = lessonTemplatesQuery.Where(lesson => lesson.DefaultTeachers.Any(teacher => teacher.Id == appPerson.Id)
                                                                         || lesson.OwnerId == appPerson.Id);
            }

            var isStudent = await UserManager.IsInRoleAsync(appUser, AppRole.Student);
            if (isStudent)
            {
                var appPerson = appUser.Person;
                if (appPerson is null) return FailureOutres.WithMessage<LessonTemplateDto[]>("User does not have associated person entity.");

                lessonTemplatesQuery = lessonTemplatesQuery.Where(lesson => lesson.DefaultStudents.Any(student => student.Id == appPerson.Id)
                                                                         || lesson.OwnerId == appPerson.Id);
            }

            var lessonTemplates = await lessonTemplatesQuery.ToArrayAsync();

            var dtos = new LessonTemplateDto[lessonTemplates.Length];
            for (int index = 0; index < lessonTemplates.Length; index++)
            {
                var lessonTemplate = lessonTemplates[index];
                dtos[index] = await InjectionService.ToDtoAsync(lessonTemplate);
            }

            return SuccessOutres.WithValue(dtos);
        }
    }
}
