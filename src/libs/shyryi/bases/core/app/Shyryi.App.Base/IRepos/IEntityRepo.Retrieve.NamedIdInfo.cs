using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface ForNamedIdInfo<TEntity, TId> :
        IRepoBase<TContext>
        where TEntity : class, IDbEntity, INamedIdentifiable<TId>
        where TId : notnull
    {
        public interface RetrieveAll :
            ForNamedIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new NamedIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveWhere :
            ForNamedIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new NamedIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveByIds :
            ForNamedIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsNamedIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new NamedIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Name = e.Name,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);

                return result;
            }
        }

        public interface RetrieveById :
            ForNamedIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>?>> RetrieveAsNamedIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id.Equals(id))
                                                         .Select(e => new NamedIdInfo<TId>
                                                         {
                                                             Id = e.Id,
                                                             Name = e.Name,
                                                         })
                                                         .FirstOrDefaultAsync();

                if (entity is null) return NotFoundOutres.Empty<NamedIdInfo<TId>?>();

                var result = SuccessOutres.WithValue(entity);
                return result!;
            }
        }
    }
}
