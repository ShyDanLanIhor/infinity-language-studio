using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.PersonNamingIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class PersonController :
    PersonNamingIdEntityControllerBase<IIlsDbDataContext, Person, Guid>.CrudWithRepo<PersonDto>
{
    public PersonController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }
}
