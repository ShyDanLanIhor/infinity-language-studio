using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class CustomCalendarLessonController :
    NamableIdEntityControllerBase<IIlsDbDataContext, CustomCalendarLesson, Guid>.CrudWithRepo<CustomCalendarLessonDto>
{
    public CustomCalendarLessonController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext)
        : base(outres, dbDataContext)
    {
    }
}