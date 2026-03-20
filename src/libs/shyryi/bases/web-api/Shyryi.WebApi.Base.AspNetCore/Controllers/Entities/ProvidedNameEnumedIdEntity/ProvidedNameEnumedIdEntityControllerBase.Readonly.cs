using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.ProvidedNameEnumedIdEntity;

public abstract partial class ProvidedNameEnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>
{
    public abstract class Readonly<TRepo, TDto> :
        DbInjectionControllerBase<TContext, TEntity, TDto>,
        IProvidedNameEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForProvidedNameEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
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

        private IProvidedNameEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum> _thisAsReadonly => this;

        [HttpGet]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsProvidedNameEnumedIdInfoAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsProvidedNameEnumedIdInfoAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsProvidedNameEnumedIdInfoByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsProvidedNameEnumedIdInfoByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>>> RetrieveAsProvidedNameEnumedIdInfoById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsProvidedNameEnumedIdInfoById(request));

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
}