using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.EnumedIdEntity;

public abstract partial class EnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>
{
    public abstract class Readonly<TRepo, TDto> :
        EnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>,
        IEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TDto : class
    {
        protected IInjectionService<TEntity, TDto> Injection => this;

        public Readonly(IOutresActionResultProvider outres, TContext dbDataContext) :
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

        private IEnumedIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId, TEnum> _thisAsReadonly => this;

        [HttpGet]
        public async Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>[]>>> RetrieveAsEnumedIdInfoAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsEnumedIdInfoAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>[]>>> RetrieveAsEnumedIdInfoByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsEnumedIdInfoByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>?>>> RetrieveAsEnumedIdInfoById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsEnumedIdInfoById(request));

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
        Readonly<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>, TDto>
        where TDto : class
    {

        private Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>> _lazyRepo;

        protected ReadonlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>>(() => new EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>(dbDataContext));
        }

        public override EnumedIdEntityRepo<TContext, TEntity, TId, TEnum> Repo => _lazyRepo.Value;
    }
}
