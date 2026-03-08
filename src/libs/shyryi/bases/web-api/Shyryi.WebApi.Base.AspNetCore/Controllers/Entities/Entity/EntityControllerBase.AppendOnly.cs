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
    public abstract class AppendOnly<TRepo, TEntity, TDto, TId> :
        Readonly<TRepo, TEntity, TDto, TId>,
        IEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {
        public AppendOnly(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId> _thisAsAppendOnly => this;

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> Create([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsAppendOnly.Create(request));
    }

    public abstract class AppendOnlyWithRepo<TEntity, TDto, TId> :
        AppendOnly<EntityRepo<TContext, TEntity, TId>, TEntity, TDto, TId>
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {
        private Lazy<EntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected AppendOnlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<EntityRepo<TContext, TEntity, TId>>(() => new EntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override EntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }
}