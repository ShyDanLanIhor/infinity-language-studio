using Shyryi.Shared.Base.Utils;

namespace Shyryi.App.Base.IServices;

public interface IInjectionService<TEntity, TDto>
    where TEntity : notnull
    where TDto : notnull
{
    public ValueTask<TEntity> FromDtoAsync(TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        var entity = CreateEmptyEntity();

        return InjectEntityAsync(entity, dto, injectionRequest);
    }

    public ValueTask<TEntity> InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        InjectionUtil.InjectBySameName(entity, dto, injectionRequest).ToArray();

        return ValueTask.FromResult(entity);
    }

    public ValueTask<TDto> FromEntityAsync(TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        var dto = CreateEmptyDto();

        return InjectDtoAsync(dto, entity, injectionRequest);
    }

    public ValueTask<TDto> InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        InjectionUtil.InjectBySameName(dto, entity, injectionRequest).ToArray();

        return ValueTask.FromResult(dto);
    }

    public TEntity CreateEmptyEntity() => Activator.CreateInstance<TEntity>();

    public TDto CreateEmptyDto() => Activator.CreateInstance<TDto>();
}
