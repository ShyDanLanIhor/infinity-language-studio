using Shyryi.Shared.Base.Utils;

namespace Shyryi.App.Base.IServices;

public static class InjectionServiceUtil
{
    public static async ValueTask<TEntity> ToEntityAsync<TEntity, TDto>(
        this IInjectionService<TEntity, TDto> service,
        TDto dto,
        InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
        where TEntity : notnull
        where TDto : notnull
    {
        var entity = await service.CreateNewEntityAsync(dto);

        await service.InjectEntityAsync(entity, dto, injectionRequest);

        return entity;
    }

    public static async ValueTask<TDto> ToDtoAsync<TEntity, TDto>(
        this IInjectionService<TEntity, TDto> service,
        TEntity entity,
        InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
        where TEntity : notnull
        where TDto : notnull
    {
        var dto = await service.CreateNewDtoAsync(entity);

        await service.InjectDtoAsync(dto, entity, injectionRequest);

        return dto;
    }
}
