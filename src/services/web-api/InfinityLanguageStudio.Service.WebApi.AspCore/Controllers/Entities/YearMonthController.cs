using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.Essentials.Enums;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class YearMonthController :
    ProvidedNameEnumedIdEntityControllerBase<YearMonthDto, int, MonthOfYear>
{
    public YearMonthController(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }
}
