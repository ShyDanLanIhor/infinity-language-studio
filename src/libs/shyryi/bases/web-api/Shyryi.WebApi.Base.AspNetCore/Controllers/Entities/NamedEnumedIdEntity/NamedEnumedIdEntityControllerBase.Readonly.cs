using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamedEnumedIdEntity;

public abstract partial class NamedEnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>
{
    public abstract class Readonly<TRepo, TDto> :
        DbInjectionControllerBase<TContext, TEntity, TDto>,
        INamedEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamedEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TDto : class
    {
        protected Readonly(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {

        }

        public abstract TRepo Repo { get; }

        private INamedEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum> _thisAsReadonly => this;

        [HttpGet]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsNamedEnumedIdInfoAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamedEnumedIdInfoAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsNamedEnumedIdInfoByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamedEnumedIdInfoByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>>> RetrieveAsNamedEnumedIdInfoById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamedEnumedIdInfoById(request));

        [HttpGet]
        public async Task<ActionResult<IRunResult<TDto[]>>> RetrieveAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAll());

        [HttpGet]
        public async Task<ActionResult<IRunResult<TId[]>>> RetrieveAsIdsAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsIdsAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<TDto[]>>> RetrieveByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<TDto?>>> RetrieveById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveById(request));
    }

    public abstract class ReadonlyWithRepo<TDto> :
        Readonly<NamedEnumedIdEntityRepo<TContext, TEntity, TId, TEnum>, TDto>
        where TDto : class
    {

        private Lazy<NamedEnumedIdEntityRepo<TContext, TEntity, TId, TEnum>> _lazyRepo;

        protected ReadonlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<NamedEnumedIdEntityRepo<TContext, TEntity, TId, TEnum>>(() => new NamedEnumedIdEntityRepo<TContext, TEntity, TId, TEnum>(dbDataContext));
        }

        public override NamedEnumedIdEntityRepo<TContext, TEntity, TId, TEnum> Repo => _lazyRepo.Value;
    }
}
