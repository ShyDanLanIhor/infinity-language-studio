using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Domain.Entities;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.IData;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Repos;

public class PublicationRepo :
    NamableIdEntityRepo<IIlsDbDataContext, Publication, Guid>
{
    public PublicationRepo(IIlsDbDataContext dbDataContext) :
        base(dbDataContext)
    {
    }

    public override IDbDataQueryable<TEntity> QueryEntities<TEntity>()
    {
        if (typeof(TEntity) == typeof(Publication))
        {
            var query = DbDataContext.DbEntity<Publication>()
                                     .OrderByDescending(p => p.PublishedDateTime);

            return (IDbDataQueryable<TEntity>)query;
        }

        return base.QueryEntities<TEntity>();
    }
}
