using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;

namespace InfinityLanguageStudio.Main.App.IServices;

public interface ILessonService :
    INamableIdEntityService<IIlsDbDataContext>.Crud<LessonDto, Guid>
{
    [ServiceProxyHttpMethod(Verb = HttpVerb.Post, AllowAnonymous = true)]
    Task<IRunResult<LessonDto[]>> GetByUserId(IdRequest<Guid> request);
}