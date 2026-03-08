using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.PersonNamingIdEntity;

public abstract partial class PersonNamingIdEntityControllerBase<TContext, TEntity, TId>
{
    public abstract class AppendOnly<TRepo, TDto> :
        Readonly<TRepo, TDto>,
        IPersonNamingIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId>
        where TRepo : IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveAll,
                      IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveWhere,
                      IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveByIds,
                      IEntityRepo<TContext>.ForPersonNamingIdInfo<TEntity, TId>.RetrieveById,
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

        private IPersonNamingIdEntityServiceProxy<TContext>.AppendOnly<TRepo, TEntity, TDto, TId> _thisAsAppendOnly => this;

        [HttpPost]
        public async Task<ActionResult<IRunOutcome>> Create([FromBody] DataRequest<TDto> request)
            => Outres.FromOutres(await _thisAsAppendOnly.Create(request));
    }

    public abstract class AppendOnlyWithRepo<TDto> :
        AppendOnly<PersonNamingIdEntityRepo<TContext, TEntity, TId>, TDto>
        where TDto : class
    {
        private readonly Lazy<PersonNamingIdEntityRepo<TContext, TEntity, TId>> _lazyRepo;

        protected AppendOnlyWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<PersonNamingIdEntityRepo<TContext, TEntity, TId>>(
                () => new PersonNamingIdEntityRepo<TContext, TEntity, TId>(dbDataContext));
        }

        public override PersonNamingIdEntityRepo<TContext, TEntity, TId> Repo => _lazyRepo.Value;
    }
}