using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using System.Linq.Expressions;
using System.Numerics;

namespace Shyryi.App.Base.IRepos;

public partial interface IEntityRepo<TContext> :
    IRepoBase<TContext>
    where TContext : IDbDataContext
{
    public interface ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum> :
        IRepoBase<TContext>
        where TEntity : class, IDbEntity, IProvidedNameEnumedIdentifiable<TId, TEnum>
        where TId : INumber<TId>, IConvertible
        where TEnum : Enum
    {
        public interface RetrieveAll :
            ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().ToArrayAsync();

                var infos = entities.Select(e => new NamedEnumedIdInfo<TId, TEnum>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveWhere :
            ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate).ToArrayAsync();

                var infos = entities.Select(e => new NamedEnumedIdInfo<TId, TEnum>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveByIds :
            ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>> RetrieveAsProvidedNameEnumedIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id)).ToArrayAsync();

                var infos = entities.Select(e => new NamedEnumedIdInfo<TId, TEnum>(e)).ToArray();

                var result = SuccessOutres.WithValue(infos);
                return result;
            }
        }

        public interface RetrieveById :
            ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>
        {
            public async Task<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>> RetrieveAsProvidedNameEnumedIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id.Equals(id)).FirstOrDefaultAsync();

                if (entity is null) return NotFoundOutres.Empty<NamedEnumedIdInfo<TId, TEnum>?>();

                var info = new NamedEnumedIdInfo<TId, TEnum>(entity);

                var result = SuccessOutres.WithValue(info);
                return result!;
            }
        }
    }
}