using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.IServices;
using Shyryi.WebApi.Base.AspNetCore.Entities.Access;
using Shyryi.WebApi.Base.AspNetCore.Utils;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Endpoints;

// Endpoint-level access of the ILS Web API: one explicit rule per endpoint, the service's or the method's own.
// Which records a caller may see is decided by the handlers, not here.
public static class IlsWebApiEndpoints
{
    public static IEndpointRouteBuilder MapIlsWebApi(this IEndpointRouteBuilder endpoints)
    {
        var teachers = WebApiAccess.Roles(AppRole.Teacher, AppRole.Administrator);

        endpoints.MapWebApiService<ILessonService>(service =>
        {
            service.Access = teachers;
            // Students read their own lessons here; the handler rejects other users' ids for them.
            service.Method(lessons => lessons.GetByUserId, WebApiAccess.Authenticated);
        });

        endpoints.MapWebApiService<ILessonTemplateService>(service => service.Access = teachers);

        endpoints.MapWebApiService<IPublicationService>(service =>
        {
            service.Access = WebApiAccess.Roles(AppRole.Administrator);
            service.Method(publications => publications.GetAllPublished, WebApiAccess.Anonymous);
        });

        // Nobody chooses a role for themselves, so nobody but an administrator may change what a role is.
        endpoints.MapWebApiService<IAppRoleService>(service => service.Access = WebApiAccess.Roles(AppRole.Administrator));

        // Open to everyone, as their controllers were. Kept as is until access to them is decided.
        endpoints.MapWebApiService<IAppPersonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IAppUserService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<ICalendarLessonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<ICustomCalendarLessonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IDailyCalendarLessonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<ILearningGroupService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<ILessonScheduleService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IMonthlyCalendarLessonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IPersonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IWeekDayService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IWeeklyCalendarLessonService>(service => service.Access = WebApiAccess.Anonymous);
        endpoints.MapWebApiService<IYearMonthService>(service => service.Access = WebApiAccess.Anonymous);

        return endpoints;
    }
}
