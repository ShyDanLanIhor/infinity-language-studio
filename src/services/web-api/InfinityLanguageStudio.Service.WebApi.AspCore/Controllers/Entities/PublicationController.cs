using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.App.IServices;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.Repos;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Controllers.Entities;

[ServiceProxyController(Roles = [AppRole.Administrator])]
public class PublicationController :
    NamableIdEntityControllerBase<IIlsDbDataContext, Publication, Guid>.Crud<PublicationRepo, PublicationDto>,
    IPublicationService
{
    public override PublicationRepo Repo { get; }

    protected IPublicationService PublicationService => this;

    public PublicationController(IOutresActionResultProvider outres, IIlsDbDataContext dbDataContext) :
        base(outres, dbDataContext)
    {
        Repo = new PublicationRepo(dbDataContext);
    }

    [HttpGet]
    public async Task<ActionResult<IRunResult<PublicationDto[]>>> GetAllPublished()
        => Outres.FromOutres(await PublicationService.GetAllPublished());

    async Task<IRunResult<PublicationDto[]>> IPublicationService.GetAllPublished()
    {
        var now = DateTime.UtcNow;

        var query = Repo.QueryEntities<Publication>().Where(publication => publication.PublishedDateTime < now);

        var publications = await query.ToArrayAsync();

        var dtos = new PublicationDto[publications.Length];
        for (int index = 0; index < publications.Length; index++)
        {
            var publication = publications[index];
            dtos[index] = await this.ToDtoAsync(publication);
        }

        return SuccessOutres.WithValue(dtos);
    }
}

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
