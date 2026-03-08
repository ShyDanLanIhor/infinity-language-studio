using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class CalendarLessonController :
    NamableIdEntityControllerBase<IIlsDbDataContext, CalendarLesson, Guid>.CrudWithRepo<CalendarLessonDto>
{
    public CalendarLessonController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext)
        : base(outres, dbDataContext)
    {
    }
}