using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Repos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Services;
using Shyryi.Essentials.Enums;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.Infra.Base.Utils;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;

public static class IlsHandlers
{
    // Every handler behind the ILS Web API contracts. Needs no database to register, so tests can map the endpoints too.
    public static IServiceCollection AddIlsHandlers(this IServiceCollection services)
    {
        // Custom handlers of this assembly (and handlers derived from the generic ones) take precedence over the AddEntities defaults.
        services.AddMediator(typeof(IlsHandlers).Assembly);

        services.AddEntities<IIlsDbDataContext>(entities =>
        {
            entities.Add<AppPerson, AppPersonDto, Guid>().WithPersonNamingIdInfo();
            entities.Add<AppRole, AppRoleDto, Guid>().WithIdInfo();
            entities.Add<AppUser, AppUserDto, Guid>().WithProvidedNameIdInfo().UseInjection<AppUserInjectionService>();
            entities.Add<CalendarLesson, CalendarLessonDto, Guid>().WithNamableIdInfo();
            entities.Add<CustomCalendarLesson, CustomCalendarLessonDto, Guid>().WithNamableIdInfo();
            entities.Add<DailyCalendarLesson, DailyCalendarLessonDto, Guid>().WithNamableIdInfo();
            entities.Add<LearningGroup, LearningGroupDto, Guid>().WithNamedIdInfo();
            entities.Add<Lesson, LessonDto, Guid>().WithNamableIdInfo();
            entities.Add<LessonSchedule, LessonScheduleDto, Guid>().WithNamedIdInfo();
            entities.Add<LessonTemplate, LessonTemplateDto, Guid>().WithNamedIdInfo();
            entities.Add<MonthlyCalendarLesson, MonthlyCalendarLessonDto, Guid>().WithNamableIdInfo();
            entities.Add<Person, PersonDto, Guid>().WithPersonNamingIdInfo();
            entities.Add<Publication, PublicationDto, Guid>().WithNamableIdInfo().UseRepo<PublicationRepo>();
            entities.Add<WeekDay, WeekDayDto, int>().WithProvidedNameEnumedIdInfo<DayOfWeek>();
            entities.Add<WeeklyCalendarLesson, WeeklyCalendarLessonDto, Guid>().WithNamableIdInfo();
            entities.Add<YearMonth, YearMonthDto, int>().WithProvidedNameEnumedIdInfo<MonthOfYear>();
        });

        return services;
    }
}
