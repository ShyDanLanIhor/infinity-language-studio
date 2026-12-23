using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Shared.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface IPublicationService :
    IEntityCrudService<PublicationDto, Guid>,
    INamableIdInfoService<PublicationDto, Guid>
{
    public Task<IRunResult<PublicationDto[]>> GetAllPublished(PublicationQuery.GetAllPublished request, CancellationToken cancellationToken = default);
}
