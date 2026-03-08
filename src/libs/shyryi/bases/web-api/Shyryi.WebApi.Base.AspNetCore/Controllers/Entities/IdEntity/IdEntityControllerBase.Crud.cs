using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.IdEntity;

public abstract partial class IdEntityControllerBase<TContext, TEntity, TId>
{
    public abstract class Crud<TRepo, TDto> :
        AppendOnly<TRepo, TDto>,
        IIdEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create,
                      IEntityRepo<TContext>.Updating<TEntity>.Update,
                      IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate,
                      IEntityRepo<TContext>.Deleting.Delete<TEntity>,
                      IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId>
        where TDto : class, IIdentifiable<TId>
    {
        public Crud(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IIdEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId> _thisAsCrud => this;

        [HttpPut]
        public async Task<ActionResult<IRunOutcome>> Update([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsCrud.Update(request));

        [HttpPut]
        public async Task<ActionResult<IRunOutcome>> CreateOrUpdate([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsCrud.CreateOrUpdate(request));

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> Delete([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsCrud.Delete(request));

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> DeleteById([FromBody] IdRequest<TId> request)
            => Outres.FromOutres(await _thisAsCrud.DeleteById(request));
    }

    public abstract class CrudWithRepo<TDto> :
        Crud<IdEntityRepo<TContext, TEntity, TId>, TDto>
        where TDto : class, IIdentifiable<TId>
    {
        private Lazy<IdEntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected CrudWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<IdEntityRepo<TContext, TEntity, TId>>(() => new IdEntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override IdEntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }
}
