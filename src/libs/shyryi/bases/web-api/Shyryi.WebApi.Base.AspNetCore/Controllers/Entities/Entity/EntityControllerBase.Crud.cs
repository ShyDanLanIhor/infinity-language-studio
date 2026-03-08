using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.Entity;

public abstract partial class EntityControllerBase<TContext>
{
    public abstract class Crud<TRepo, TEntity, TDto, TId> :
        AppendOnly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create,
                      IEntityRepo<TContext>.Updating<TEntity>.Update,
                      IEntityRepo<TContext>.CreatingOrUpdating<TEntity>.CreateOrUpdate,
                      IEntityRepo<TContext>.Deleting.Delete<TEntity>,
                      IEntityRepo<TContext>.Deleting.DeleteById<TEntity, TId>
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {
        public Crud(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId> _thisAsCrud => this;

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

    public abstract class CrudWithRepo<TEntity, TDto, TId> :
        Crud<EntityRepo<TContext, TEntity, TId>, TEntity, TDto, TId>
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {
        private Lazy<EntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected CrudWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<EntityRepo<TContext, TEntity, TId>>(() => new EntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override EntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }
}