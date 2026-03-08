using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Shared.Base.IData;

public interface IDbDataContext :
    IDisposable,
    IAsyncDisposable
{
    IDbEntityQueryable<TEntity> DbEntity<TEntity>(string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> AddDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> AddDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> UpdateDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> UpdateDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> RemoveDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> RemoveDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> ContainsDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity;

    Task<IRunOutcome> SaveChangesAsync();

    IDbDataQueryable<TEntity> GetDbDataQueryable<TEntity>(IQueryable<TEntity> queryable);
}
