using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace InfinityLanguageStudio.Main.App.IServices;

public interface IPublicationService :
    INamableIdEntityService<IIlsDbDataContext>.Crud<PublicationDto, Guid>
{
    [ServiceProxyHttpMethod(Verb = HttpVerb.Get, AllowAnonymous = true)]
    Task<IRunResult<PublicationDto[]>> GetAllPublished();
}
