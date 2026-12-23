using InfinityLanguageStudio.Main.Shared.Queries;
using InfinityLanguageStudio.Main.Domain.Entities;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Service.WebApi.AspCore.Repos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.IData;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;

public static class PublicationQueryHandler
{
    public class GetAllPublished :
        IQueryHandler<PublicationQuery.GetAllPublished, IRunResult<PublicationDto[]>>
    {
        protected readonly PublicationRepo Repo;
        protected readonly IInjectionService<Publication, PublicationDto> InjectionService;

        public GetAllPublished(PublicationRepo repo, IInjectionService<Publication, PublicationDto> injectionService)
        {
            Repo = repo;
            InjectionService = injectionService;
        }

        public async Task<IRunResult<PublicationDto[]>> Handle(PublicationQuery.GetAllPublished query, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var publicationsQuery = Repo.QueryEntities<Publication>().Where(publication => publication.PublishedDateTime < now);

            var publications = await publicationsQuery.ToArrayAsync();

            var dtos = new PublicationDto[publications.Length];
            for (int index = 0; index < publications.Length; index++)
            {
                var publication = publications[index];
                dtos[index] = await InjectionService.ToDtoAsync(publication);
            }

            return SuccessOutres.WithValue(dtos);
        }
    }
}
