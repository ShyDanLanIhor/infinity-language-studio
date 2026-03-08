using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.Utils;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.NamableIdEntity;

public abstract partial class NamableIdEntityControllerBase<TContext, TEntity, TId>
{
    public abstract class Readonly<TRepo, TDto> :
        DbControllerBase<TContext>,
        INamableIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForNamableIdInfo<TEntity, TId>.RetrieveById,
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

        private INamableIdEntityServiceProxy<TContext>.Readonly<TRepo, TEntity, TDto, TId> _thisAsReadonly => this;

        [HttpGet]
        public async Task<ActionResult<IRunResult<NamableIdInfo<TId>[]>>> RetrieveAsNamableIdInfoAll()
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamableIdInfoAll());

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamableIdInfo<TId>[]>>> RetrieveAsNamableIdInfoByIds([FromBody] IdsRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamableIdInfoByIds(request));

        [HttpPost]
        public async Task<ActionResult<IRunResult<NamableIdInfo<TId>?>>> RetrieveAsNamableIdInfoById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsReadonly.RetrieveAsNamableIdInfoById(request));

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