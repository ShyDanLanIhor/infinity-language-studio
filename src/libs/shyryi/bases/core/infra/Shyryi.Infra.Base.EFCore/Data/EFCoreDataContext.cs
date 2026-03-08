using Microsoft.EntityFrameworkCore;
using Shyryi.Essentials.OutcomeResult.Enums;
using Shyryi.Essentials.OutcomeResult.Impl;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.EFCore.Utils;
using Shyryi.Infra.Base.Utils;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;

namespace Shyryi.Infra.Base.EFCore.Data;

public class EFCoreDbDataContext<TDbContext> :
    IDbDataContext
    where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;

    public EFCoreDbDataContext(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IDbEntityQueryable<TEntity> DbEntity<TEntity>(string? entityName = null)
        where TEntity : class, IDbEntity
    {
        IQueryable<TEntity> queryable;

        if (string.IsNullOrWhiteSpace(entityName))
        {
            queryable = _dbContext.Set<TEntity>();
        }
        else
        {
            var entityType = _dbContext.Model.GetEntityTypes()
                                             .FirstOrDefault(et => et.GetTableName() == entityName
                                                                || et.Name.EndsWith(entityName));

            if (entityType == null)
                throw new InvalidOperationException($"Entity with name '{entityName}' not found in DbContext model.");

            var clrType = entityType.ClrType;

            if (!typeof(TEntity).IsAssignableFrom(clrType))
                throw new InvalidOperationException($"Entity type '{clrType}' is not assignable to '{typeof(TEntity)}'.");

            var method = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                                          .MakeGenericMethod(clrType);
            var dbSet = (IQueryable)method.Invoke(_dbContext, null)!;

            queryable = dbSet.Cast<TEntity>();
        }

        return queryable.ToDbEntityQueryable();
    }

    public async Task<IRunOutcome> AddDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        await dbSet.AddAsync(entity);

        var outcome = SuccessOutres.Empty();

        return outcome;
    }

    public async Task<IRunOutcome> AddDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        await dbSet.AddRangeAsync(entities);

        var outcome = SuccessOutres.Empty();

        return outcome;
    }

    public Task<IRunOutcome> UpdateDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        dbSet.Update(entity);

        var outcome = SuccessOutres.Empty();

        return Task.FromResult((IRunOutcome)outcome);
    }

    public Task<IRunOutcome> UpdateDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        dbSet.UpdateRange(entities);

        var outcome = SuccessOutres.Empty();

        return Task.FromResult((IRunOutcome)outcome);
    }

    public Task<IRunOutcome> RemoveDbEntityAsync<TEntity>(TEntity entity, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        dbSet.Remove(entity);

        var outcome = SuccessOutres.Empty();

        return Task.FromResult((IRunOutcome)outcome);
    }

    public Task<IRunOutcome> RemoveDbEntitiesAsync<TEntity>(IEnumerable<TEntity> entities, string? entityName = null) where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        dbSet.RemoveRange(entities);

        var outcome = SuccessOutres.Empty();

        return Task.FromResult((IRunOutcome)outcome);
    }

    public async Task<IRunOutcome> ContainsDbEntityAsync<TEntity>(TEntity entity, string? entityName = null)
        where TEntity : class, IDbEntity
    {
        var dbSet = GetDbSet<TEntity>(entityName);
        var contains = await dbSet.ContainsAsync(entity);

        IRunOutcome outcome = contains ? SuccessOutres.Empty() : NotFoundOutres.Empty();

        return outcome;
    }

    public Task<IRunOutcome> SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync()
                         .ContinueWith(t =>
                         {
                             if (t.IsFaulted)
                             {
                                 var outcome = new RunOutcome
                                 {
                                     State = OutcomeState.Failure,
                                     Message = t.Exception?.Message ?? "Save failed",
                                 };
                                 return (IRunOutcome)outcome;
                             }
                             else
                             {
                                 var outcome = new RunOutcome
                                 {
                                     State = OutcomeState.Success,
                                 };
                                 return (IRunOutcome)outcome;
                             }
                         });
    }

    private DbSet<TEntity> GetDbSet<TEntity>(string? entityName = null) where TEntity : class, IDbEntity
    {
        if (string.IsNullOrEmpty(entityName))
        {
            return _dbContext.Set<TEntity>();
        }

        var entityType = _dbContext.Model.GetEntityTypes()
                                         .FirstOrDefault(et => et.GetTableName() == entityName
                                                            || et.Name.EndsWith(entityName));

        if (entityType == null)
            throw new InvalidOperationException($"Entity with name '{entityName}' not found.");

        var clrType = entityType.ClrType;

        if (!typeof(TEntity).IsAssignableFrom(clrType))
            throw new InvalidOperationException($"Entity type '{clrType}' is not assignable to '{typeof(TEntity)}'.");

        var method = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                                      .MakeGenericMethod(clrType);

        return (DbSet<TEntity>)method.Invoke(_dbContext, null)!;
    }

    public IDbDataQueryable<TEntity> GetDbDataQueryable<TEntity>(IQueryable<TEntity> queryable)
    {
        return queryable.ToDbDataQueryable();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _dbContext.DisposeAsync();
    }
}
