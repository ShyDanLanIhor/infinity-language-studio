using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Shared.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.IServices.Entities;
using Shyryi.Shared.Base.IServices.Infos;

namespace InfinityLanguageStudio.Main.Shared.IServices;

public interface IAppPersonService :
    IEntityCrudService<AppPersonDto, Guid>,
    IPersonNamingIdInfoService<AppPersonDto, Guid>
{
    public Task<IRunResult<List<AppPersonDto>>> GetByRole(AppPersonQuery.GetByRole request, CancellationToken cancellationToken = default);

    public Task<IRunResult<AppPersonDto>> GetByUserId(AppPersonQuery.GetByUserId request, CancellationToken cancellationToken = default);
}
