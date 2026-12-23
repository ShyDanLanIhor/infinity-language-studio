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

public static class LessonQueryHandler
{
    public class GetByUserId :
        IQueryHandler<LessonQuery.GetByUserId, IRunResult<LessonDto[]>>
    {
        protected readonly IIlsDbDataContext DbDataContext;
        protected readonly UserManager<AppUser> UserManager;
        protected readonly IInjectionService<Lesson, LessonDto> InjectionService;
        protected readonly ISender Sender;
        protected readonly ICurrentUser CurrentUser;

        public GetByUserId(IIlsDbDataContext dbDataContext, UserManager<AppUser> userManager, IInjectionService<Lesson, LessonDto> injectionService, ISender sender, ICurrentUser currentUser)
        {
            DbDataContext = dbDataContext;
            UserManager = userManager;
            InjectionService = injectionService;
            Sender = sender;
            CurrentUser = currentUser;
        }

        // Students see only their own lessons. Teachers and administrators can read every lesson through the entity endpoints anyway.
        public static bool CanReadLessonsOf(ICurrentUser currentUser, Guid userId)
            => currentUser.IsInRole(AppRole.Teacher)
            || currentUser.IsInRole(AppRole.Administrator)
            || (Guid.TryParse(currentUser.Id, out var currentUserId) && currentUserId == userId);

        public async Task<IRunResult<LessonDto[]>> Handle(LessonQuery.GetByUserId query, CancellationToken cancellationToken)
        {
            var id = query.UserId;

            if (!CanReadLessonsOf(CurrentUser, id)) return UnauthorizedOutres.WithMessage<LessonDto[]>("Only teachers and administrators can read the lessons of other users.");

            var appUser = await UserManager.FindByIdAsync(id.ToString());
            if (appUser is null) return NotFoundOutres.WithMessage<LessonDto[]>("Could not find user by id.");

            var isAdmin = await UserManager.IsInRoleAsync(appUser, AppRole.Administrator);
            if (isAdmin) return await Sender.Send(new EntityQuery<LessonDto, Guid>.RetrieveAll(), cancellationToken);

            var lessonsQuery = DbDataContext.DbEntity<Lesson>().AsDbDataQueryable();

            var isTeacher = await UserManager.IsInRoleAsync(appUser, AppRole.Teacher);
            if (isTeacher)
            {
                var appPerson = appUser.Person;
                if (appPerson is null) return FailureOutres.WithMessage<LessonDto[]>("User does not have associated person entity.");

                lessonsQuery = lessonsQuery.Where(lesson => lesson.Teachers.Any(teacher => teacher.Id == appPerson.Id)
                                                         || lesson.OwnerId == appPerson.Id);
            }

            var isStudent = await UserManager.IsInRoleAsync(appUser, AppRole.Student);
            if (isStudent)
            {
                var appPerson = appUser.Person;
                if (appPerson is null) return FailureOutres.WithMessage<LessonDto[]>("User does not have associated person entity.");

                lessonsQuery = lessonsQuery.Where(lesson => lesson.Students.Any(student => student.Id == appPerson.Id)
                                                         || lesson.OwnerId == appPerson.Id);
            }

            var lessons = await lessonsQuery.ToArrayAsync();

            var dtos = new LessonDto[lessons.Length];
            for (int index = 0; index < lessons.Length; index++)
            {
                var lesson = lessons[index];
                dtos[index] = await InjectionService.ToDtoAsync(lesson);
            }

            return SuccessOutres.WithValue(dtos);
        }
    }
}
