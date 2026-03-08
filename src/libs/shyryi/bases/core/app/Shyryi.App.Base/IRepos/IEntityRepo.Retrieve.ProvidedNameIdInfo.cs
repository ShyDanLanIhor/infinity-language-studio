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
    public interface ForProvidedNameIdInfo<TEntity, TId> :
        IRepoBase<TContext>
        where TEntity : class, IDbEntity, IProvidedNameIdentifiable<TId>
        where TId : notnull
    {
        public interface RetrieveAll :
            ForProvidedNameIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsProvidedNameIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().ToArrayAsync();

                var infos = entities.Select(e => new NamedIdInfo<TId>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveWhere :
            ForProvidedNameIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsProvidedNameIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate).ToArrayAsync();

                var infos = entities.Select(e => new NamedIdInfo<TId>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveByIds :
            ForProvidedNameIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>[]>> RetrieveAsProvidedNameIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id)).ToArrayAsync();

                var infos = entities.Select(e => new NamedIdInfo<TId>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveById :
            ForProvidedNameIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<NamedIdInfo<TId>?>> RetrieveAsProvidedNameIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().FirstOrDefaultAsync(e => e.Id!.Equals(id));

                if (entity is null) return NotFoundOutres.Empty<NamedIdInfo<TId>?>();

                var info = new NamedIdInfo<TId>(entity);

                var result = SuccessOutres.WithValue(info);
                return result!;
            }
        }
    }
}