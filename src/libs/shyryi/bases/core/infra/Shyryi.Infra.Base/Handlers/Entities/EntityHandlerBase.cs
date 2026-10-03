using Shyryi.App.Base.IServices;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.Shared.Base.Utils;

namespace Shyryi.Infra.Base.Handlers.Entities;

public abstract class EntityHandlerBase<TContext, TEntity, TDto>
    where TContext : IDbDataContext
    where TEntity : class, IDbEntity
    where TDto : class
{
    protected TContext DbDataContext { get; }
    protected IInjectionService<TEntity, TDto> InjectionService { get; }

    protected EntityHandlerBase(TContext dbDataContext, IInjectionService<TEntity, TDto> injectionService)
    {
        DbDataContext = dbDataContext;
        InjectionService = injectionService;
    }

    protected virtual InjectionUtil.InjectionBySameNameRequest GetDefaultInjectionRequest(string[]? ignoredMemberNames = null) => new InjectionUtil.InjectionBySameNameRequest
    {
        IgnoredMemberNames = ignoredMemberNames ?? Enumerable.Empty<string>(),
        DbDataContext = DbDataContext,
    };

    protected async Task<TDto[]> ToDtosAsync(TEntity[] entities)
    {
        var dtos = new TDto[entities.Length];
        for (int index = 0; index < entities.Length; index++)
        {
            var entity = entities[index];

            dtos[index] = await InjectionService.ToDtoAsync(entity, GetDefaultInjectionRequest());
        }

        return dtos;
    }
}
