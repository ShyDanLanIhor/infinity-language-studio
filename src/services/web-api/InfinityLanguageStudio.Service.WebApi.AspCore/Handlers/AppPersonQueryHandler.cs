using InfinityLanguageStudio.Main.App.IData;
using InfinityLanguageStudio.Main.Shared.Dtos;
using InfinityLanguageStudio.Main.Infra.Entities;
using InfinityLanguageStudio.Main.Shared.Queries;
using Microsoft.AspNetCore.Identity;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Outres.Entities.OutresBases;

namespace InfinityLanguageStudio.Service.WebApi.AspCore.Handlers;

public static class AppPersonQueryHandler
{
    public class GetByRole :
        IQueryHandler<AppPersonQuery.GetByRole, IRunResult<List<AppPersonDto>>>
    {
        protected readonly RoleManager<AppRole> RoleManager;
        protected readonly UserManager<AppUser> UserManager;
        protected readonly IInjectionService<AppPerson, AppPersonDto> InjectionService;

        public GetByRole(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IInjectionService<AppPerson, AppPersonDto> injectionService)
        {
            RoleManager = roleManager;
            UserManager = userManager;
            InjectionService = injectionService;
        }

        public async Task<IRunResult<List<AppPersonDto>>> Handle(AppPersonQuery.GetByRole query, CancellationToken cancellationToken)
        {
            var roleName = query.RoleName;

            if (roleName.IsNullOrWhiteSpace()) return InvalidOutres.WithMessage<List<AppPersonDto>>("Role name is required");

            var exists = await RoleManager.RoleExistsAsync(roleName);
            if (!exists) return NotFoundOutres.WithMessage<List<AppPersonDto>>($"Role '{roleName}' does not exist");

            var usersInRole = await UserManager.GetUsersInRoleAsync(roleName);

            var people = usersInRole.Select(user => user.Person!)
                                    .ToNotNull().ToArray();

            var dtos = new List<AppPersonDto>(people.Length);
            foreach (var person in people)
            {
                var dto = await InjectionService.ToDtoAsync(person);
                dtos.Add(dto);
            }

            return SuccessOutres.WithValue(dtos);
        }
    }

    public class GetByUserId :
        IQueryHandler<AppPersonQuery.GetByUserId, IRunResult<AppPersonDto>>
    {
        protected readonly IIlsDbDataContext DbDataContext;
        protected readonly IInjectionService<AppPerson, AppPersonDto> InjectionService;

        public GetByUserId(IIlsDbDataContext dbDataContext, IInjectionService<AppPerson, AppPersonDto> injectionService)
        {
            DbDataContext = dbDataContext;
            InjectionService = injectionService;
        }

        public async Task<IRunResult<AppPersonDto>> Handle(AppPersonQuery.GetByUserId query, CancellationToken cancellationToken)
        {
            var id = query.UserId;

            var entity = await DbDataContext.DbEntity<AppPerson>().FirstOrDefaultAsync(e => e.UserId == id);
            if (entity is null) return NotFoundOutres.WithMessage<AppPersonDto>("Could not find");

            var dto = await InjectionService.ToDtoAsync(entity);

            return SuccessOutres.WithValue(dto);
        }
    }
}
