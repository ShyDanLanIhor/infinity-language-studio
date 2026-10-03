using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.Entities.Providers;
using Shyryi.Shared.Base.Utils;

namespace Shyryi.Infra.Base.Services;

// Default entity <-> DTO mapping; derive from it to customize one entity (e.g. load extra data into the DTO).
public class InjectionService<TEntity, TDto> :
    IInjectionService<TEntity, TDto>
    where TEntity : notnull
    where TDto : notnull
{
    public virtual ValueTask InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectEntityGeneric(entity, dto);

        return ValueTask.CompletedTask;
    }

    public virtual ValueTask InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectDtoGeneric(dto, entity);

        return ValueTask.CompletedTask;
    }

    public virtual ValueTask<TEntity> CreateNewEntityAsync(TDto dto)
    {
        var entity = AssemblerProvider.CreateEntityGeneric<TEntity, TDto>(dto);

        return ValueTask.FromResult(entity);
    }

    public virtual ValueTask<TDto> CreateNewDtoAsync(TEntity entity)
    {
        var dto = AssemblerProvider.CreateDtoGeneric<TDto, TEntity>();

        return ValueTask.FromResult(dto);
    }
}
