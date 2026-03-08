using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.EnumedIdEntity;

public abstract partial class EnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>
{
    public abstract class AppendOnly<TRepo, TDto> :
        Readonly<TRepo, TDto>,
        IEnumedIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
                      IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>,
                      IEntityRepo<TContext>.Creating<TEntity>.Create
        where TDto : class
    {
        protected AppendOnly(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IEnumedIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId, TEnum> _thisAsAppendOnly => this;

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> Create([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsAppendOnly.Create(request));
    }

    public abstract class AppendOnlyWithRepo<TDto> :
        AppendOnly<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>, TDto>
        where TDto : class
    {
        private Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>> _lazyRepo;

        protected AppendOnlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>>(() => new EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>(dbDataContext));
        }

        public override EnumedIdEntityRepo<TContext, TEntity, TId, TEnum> Repo => _lazyRepo.Value;
    }
}
