using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.IdEntity;

public abstract partial class IdEntityControllerBase<TContext, TEntity, TId>
{
    public abstract class AppendOnly<TRepo, TDto> :
        Readonly<TRepo, TDto>,
        IIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForIdInfo<TEntity, TId>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TDto : class
    {
        public AppendOnly(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId> _thisAsAppendOnly => this;

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> Create([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsAppendOnly.Create(request));
    }

    public abstract class AppendOnlyWithRepo<TDto> :
        AppendOnly<IdEntityRepo<TContext, TEntity, TId>, TDto>
        where TDto : class
    {
        private Lazy<IdEntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected AppendOnlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<IdEntityRepo<TContext, TEntity, TId>>(() => new IdEntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override IdEntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }
}
