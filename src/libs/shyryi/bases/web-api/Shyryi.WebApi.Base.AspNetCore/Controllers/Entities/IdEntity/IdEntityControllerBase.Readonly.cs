using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.IdEntity;

public abstract partial class IdEntityControllerBase<TContext, TEntity, TId>
{
    public abstract class Readonly<TRepo, TDto> :
        DbControllerBase<TContext>,
        IIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TDto : class
    {
        protected IInjectionService<TEntity, TDto> Injection => this;

        protected Readonly(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {

        }

        protected virtual ValueTask<TEntity> InjectEntityInternalAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
        {
            InjectionUtil.InjectBySameName(entity, dto, injectionRequest).ToArray();

            return ValueTask.FromResult(entity);
        }

        ValueTask<TEntity> IInjectionService<TEntity, TDto>.InjectEntityAsync(TEntity entity, TDto dto, InjectionUtil.InjectionBySameNameRequest? injectionRequest)
            => InjectEntityInternalAsync(entity, dto, injectionRequest);

        protected virtual ValueTask<TDto> InjectDtoInternalAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest = null)
        {
            InjectionUtil.InjectBySameName(dto, entity, injectionRequest).ToArray();

            return ValueTask.FromResult(dto);
        }

        ValueTask<TDto> IInjectionService<TEntity, TDto>.InjectDtoAsync(TDto dto, TEntity entity, InjectionUtil.InjectionBySameNameRequest? injectionRequest)
            => InjectDtoInternalAsync(dto, entity, injectionRequest);

        public abstract TRepo Repo { get; }

        private IIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId> _thisAsReadonly => this;

        [HttpGet]
        public async Task<ActionResult<IRunResult<IdInfo<TId>[]>>> RetrieveAsIdInfoAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsIdInfoAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<IdInfo<TId>[]>>> RetrieveAsIdInfoByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsIdInfoByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<IdInfo<TId>?>>> RetrieveAsIdInfoById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsIdInfoById(request));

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
        Readonly<IdEntityRepo<TContext, TEntity, TId>, TDto>
        where TDto : class
    {

        private Lazy<IdEntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected ReadonlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<IdEntityRepo<TContext, TEntity, TId>>(() => new IdEntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override IdEntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }

}