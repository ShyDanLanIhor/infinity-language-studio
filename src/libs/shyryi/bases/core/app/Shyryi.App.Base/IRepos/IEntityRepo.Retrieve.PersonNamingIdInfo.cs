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
    public interface ForPersonNamingIdInfo<TEntity, TId> :
        IRepoBase<TContext>
        where TEntity : class, IDbEntity, IPersonNamingIdentifiable<TId>
        where TId : notnull
    {
        public interface RetrieveAll :
            ForPersonNamingIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoAllAsync()
            {
                var entities = await QueryEntities<TEntity>().Select(e => new PersonNamingIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Nickname = e.Nickname,
                                                                 Prefix = e.Prefix,
                                                                 FirstName = e.FirstName,
                                                                 MiddleName = e.MiddleName,
                                                                 LastName = e.LastName,
                                                                 PatronymicName = e.PatronymicName,
                                                                 MaidenName = e.MaidenName,
                                                                 Suffix = e.Suffix,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);
                return result;
            }
        }

        public interface RetrieveWhere :
            ForPersonNamingIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoWhereAsync(Expression<Func<TEntity, bool>> predicate)
            {
                var entities = await QueryEntities<TEntity>().Where(predicate)
                                                             .Select(e => new PersonNamingIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Nickname = e.Nickname,
                                                                 Prefix = e.Prefix,
                                                                 FirstName = e.FirstName,
                                                                 MiddleName = e.MiddleName,
                                                                 LastName = e.LastName,
                                                                 PatronymicName = e.PatronymicName,
                                                                 MaidenName = e.MaidenName,
                                                                 Suffix = e.Suffix,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);
                return result;
            }
        }

        public interface RetrieveByIds :
            ForPersonNamingIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<PersonNamingIdInfo<TId>[]>> RetrieveAsPersonNamingIdInfoByIdsAsync(IEnumerable<TId> ids)
            {
                var entities = await QueryEntities<TEntity>().Where(e => ids.Contains(e.Id))
                                                             .Select(e => new PersonNamingIdInfo<TId>
                                                             {
                                                                 Id = e.Id,
                                                                 Nickname = e.Nickname,
                                                                 Prefix = e.Prefix,
                                                                 FirstName = e.FirstName,
                                                                 MiddleName = e.MiddleName,
                                                                 LastName = e.LastName,
                                                                 PatronymicName = e.PatronymicName,
                                                                 MaidenName = e.MaidenName,
                                                                 Suffix = e.Suffix,
                                                             })
                                                             .ToArrayAsync();

                var result = SuccessOutres.WithValue(entities);
                return result;
            }
        }

        public interface RetrieveById :
            ForPersonNamingIdInfo<TEntity, TId>
        {
            public async Task<IRunResult<PersonNamingIdInfo<TId>?>> RetrieveAsPersonNamingIdInfoByIdAsync(TId id)
            {
                var entity = await QueryEntity<TEntity>().Where(e => e.Id.Equals(id))
                                                         .Select(e => new PersonNamingIdInfo<TId>
                                                         {
                                                             Id = e.Id,
                                                             Nickname = e.Nickname,
                                                             Prefix = e.Prefix,
                                                             FirstName = e.FirstName,
                                                             MiddleName = e.MiddleName,
                                                             LastName = e.LastName,
                                                             PatronymicName = e.PatronymicName,
                                                             MaidenName = e.MaidenName,
                                                             Suffix = e.Suffix,
                                                         })
                                                         .FirstOrDefaultAsync();

                if (entity is null) return NotFoundOutres.Empty<PersonNamingIdInfo<TId>?>();

                var result = SuccessOutres.WithValue(entity);
                return result!;
            }
        }
    }
}