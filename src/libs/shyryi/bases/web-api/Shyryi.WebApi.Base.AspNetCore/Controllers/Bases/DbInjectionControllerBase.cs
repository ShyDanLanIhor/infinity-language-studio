using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.Entities.Providers;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;

public abstract class DbInjectionControllerBase<TContext, TEntity, TDto> :
    DbControllerBase<TContext>,
    IInjectionService<TEntity, TDto>
    where TContext : IDbDataContext
    where TEntity : notnull
    where TDto : notnull
{
    protected DbInjectionControllerBase(IOutresActionResultProvider outres, TContext dbDataContext) :
        base(outres, dbDataContext)
    {
    }

    protected virtual ValueTask InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectEntityGeneric(entity, dto);

        return ValueTask.CompletedTask;
    }

    protected virtual ValueTask InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
    {
        AssemblerProvider.InjectDtoGeneric(dto, entity);

        return ValueTask.CompletedTask;
    }

    ValueTask IInjectionService<TEntity, TDto>.InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest)
        => InjectEntityAsync(entity, dto, injectionRequest);

    ValueTask IInjectionService<TEntity, TDto>.InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest)
        => InjectDtoAsync(dto, entity, injectionRequest);
}
