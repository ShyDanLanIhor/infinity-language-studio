using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Infra.Dtos;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;

namespace InfinityLanguageStudio.Main.Infra.IServices;

public interface IAppPersonService :
    IPersonNamingIdEntityService<IIlsDbDataContext>.Crud<AppPersonDto, Guid>
{
    [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
    public Task<IRunResult<AppPersonDto>> GetByUserId(IdRequest<Guid> request);

    [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
    public Task<IRunResult<List<AppPersonDto>>> GetByRole(DataRequest<string> request);
}
