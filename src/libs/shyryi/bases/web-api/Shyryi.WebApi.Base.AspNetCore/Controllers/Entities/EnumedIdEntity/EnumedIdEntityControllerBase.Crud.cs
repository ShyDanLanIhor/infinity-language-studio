using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.IRepos;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Infra.Base.IServices;
using Shyryi.Infra.Base.Repos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities.EnumedIdEntity;

public abstract partial class EnumedIdEntityControllerBase<TContext, TEntity, TId, TEnum>
{
    public abstract class Crud<TRepo, TDto> :
        AppendOnly<TRepo, TDto>,
        IEnumedIdEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId, TEnum>
        where TRepo : IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveAll,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveWhere,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveByIds,
                      IEntityRepo<TContext>.ForEnumedIdInfo<TEntity, TId, TEnum>.RetrieveById,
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
        where TDto : class, IEnumedIdentifiable<TId, TEnum>
    {
        protected Crud(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
        }

        private IEnumedIdEntityServiceProxy<TContext>.Crud<TRepo, TEntity, TDto, TId, TEnum> _thisAsCrud => this;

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
        Crud<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>, TDto>
        where TDto : class, IEnumedIdentifiable<TId, TEnum>
    {
        private Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>> _lazyRepo;

        protected CrudWithRepo(IOutresActionResultProvider outres, TContext dbDataContext) :
            base(outres, dbDataContext)
        {
            _lazyRepo = new Lazy<EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>>(() => new EnumedIdEntityRepo<TContext, TEntity, TId, TEnum>(dbDataContext));
        }

        public override EnumedIdEntityRepo<TContext, TEntity, TId, TEnum> Repo => _lazyRepo.Value;
    }
}
