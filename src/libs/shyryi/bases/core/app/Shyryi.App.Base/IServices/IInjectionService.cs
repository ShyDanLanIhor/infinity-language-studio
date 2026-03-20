using Shyryi.Shared.Base.Entities.Providers;
using Shyryi.Shared.Base.Utils;

namespace Shyryi.App.Base.IServices;

public interface IInjectionService<TEntity, TDto>
    where TEntity : notnull
    where TDto : notnull
{
    public ValueTask InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectEntityGeneric(entity, dto);

        return ValueTask.CompletedTask;
    }

    public ValueTask InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectDtoGeneric(dto, entity);

        return ValueTask.CompletedTask;
    }

    public ValueTask<TEntity> CreateNewEntityAsync(TDto dto)
    {
        var entity = AssemblerProvider.CreateEntityGeneric<TEntity, TDto>(dto);

        return ValueTask.FromResult(entity);
    }

    public ValueTask<TDto> CreateNewDtoAsync(TEntity entity)
    {
        var dto = AssemblerProvider.CreateDtoGeneric<TDto, TEntity>();

        return ValueTask.FromResult(dto);
    }
}
