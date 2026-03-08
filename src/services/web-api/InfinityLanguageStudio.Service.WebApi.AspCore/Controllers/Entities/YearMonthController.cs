using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Enums;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.ProvidedNameEnumedIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class YearMonthController :
    ProvidedNameEnumedIdEntityControllerBase<IIlsDbDataContext, YearMonth, int, MonthOfYear>.CrudWithRepo<YearMonthDto>
{
    public YearMonthController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext)
        : base(outres, dbDataContext)
    {
    }
}