using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;

namespace InfinityLanguageStudio.Main.App.IServices;

public interface ILessonTemplateService :
    INamedIdEntityService<IIlsDbDataContext>.Crud<LessonTemplateDto, Guid>
{
    [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
    Task<IRunResult<LessonTemplateDto[]>> GetByUserId(IdRequest<Guid> request);
}