using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.App.IServices;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamedIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController]
public class LearningGroupController :
    NamedIdEntityControllerBase<IIlsDbDataContext, LearningGroup, Guid>.CrudWithRepo<LearningGroupDto>,
    ILearningGroupService
{
    public LearningGroupController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext)
        : base(outres, dbDataContext)
    {
    }
}