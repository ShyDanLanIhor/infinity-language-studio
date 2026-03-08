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
    public interface ForNamableIdInfo<TEntity, TId> :
        IRepoBase<TContext>
        where TEntity : class, IDbEntity, INamableIdentifiable<TId>
        where TId : notnull
    {
        public interface RetrieveAll :
            ForNamableIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamableIdInfo<TId>[]>> RetrieveAsNamableIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new NamableIdInfo<TId>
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
            ForNamableIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamableIdInfo<TId>[]>> RetrieveAsNamableIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new NamableIdInfo<TId>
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
            ForNamableIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamableIdInfo<TId>[]>> RetrieveAsNamableIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new NamableIdInfo<TId>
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
            ForNamableIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamableIdInfo<TId>?>> RetrieveAsNamableIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id!.Equals(id))
                                                         .Select(e => new NamableIdInfo<TId>
                                                         {
                                                             Id = e.Id,
                                                             Name = e.Name,
                                                         })
                                                         .FirstOrDefaultAsync();

                if (entity is null) return NotFoundOutres.Empty<NamableIdInfo<TId>?>();

                var result = SuccessOutres.WithValue(entity);
                return result!;
            }
        }
    }
}