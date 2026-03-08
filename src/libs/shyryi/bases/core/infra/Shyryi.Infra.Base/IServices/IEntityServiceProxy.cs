using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.App.Base.IRepos;
using Shyryi.App.Base.IServices;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.OutcomeResult.Mappers;
using Shyryi.Essentials.OutcomeResult.Utils;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;
using Shyryi.Shared.Base.Interfaces;
using Shyryi.Shared.Base.Utils;

namespace Shyryi.Infra.Base.IServices;

public interface IEntityServiceProxy<TContext> :
    IDbServiceBase<TContext>,
    IEntityService<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface Readonly<TRepo, TEntity, TDto, TId> :
        IEntityServiceProxy<TContext>,
        IEntityService<TContext>.Readonly<TDto, TId>,
        IInjectionService<TEntity, TDto>
        where TRepo : IEntityRepo<TContext>.Retrieving.RetrieveAll<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveWhere<TEntity>,
                      IEntityRepo<TContext>.Retrieving.RetrieveAllAsIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveByIds<TEntity, TId>,
                      IEntityRepo<TContext>.Retrieving.RetrieveById<TEntity, TId>
        where TEntity : class, IDbEntity, IIdentifiable<TId>
        where TDto : class
        where TId : notnull
    {
        public TRepo Repo { get; }

        protected InjectionUtil.InjectionBySameNameRequest GetDefaultInjectionRequest(string[]? ignoredMemberNames = null) => new InjectionUtil.InjectionBySameNameRequest
        {
            IgnoredMemberNames = ignoredMemberNames ?? Enumerable.Empty<string>(),
            DbDataContext = DbDataContext,
        };

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        async Task<IRunResult<TDto[]>> IEntityService<TContext>.Readonly<TDto, TId>.RetrieveAll()
        {
            var entitiesResult = await Repo.RetrieveAllAsync();

            if (entitiesResult.IsFailed()) return entitiesResult.MapRunResult(Array.Empty<TDto>());

            var dtos = new TDto[entitiesResult.Value.Length];
            for (int index = 0; index < entitiesResult.Value.Length; index++)
            {
                var entity = entitiesResult.Value[index];

                dtos[index] = await FromEntityAsync(entity, GetDefaultInjectionRequest());
            }

            var result = SuccessOutres.WithValue(dtos);

            return result!;
        }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        async Task<IRunResult<TId[]>> IEntityService<TContext>.Readonly<TDto, TId>.RetrieveAsIdsAll()
            => await Repo.RetrieveAllAsIdsAsync();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<TDto[]>> IEntityService<TContext>.Readonly<TDto, TId>.RetrieveByIds(IdsRequest<TId> request)
        {
            var ids = request.Ids;

            var entitiesResult = await Repo.RetrieveByIdsAsync(ids);

            if (entitiesResult.IsFailed()) return entitiesResult.MapRunResult(Array.Empty<TDto>());

            var dtos = new TDto[entitiesResult.Value.Length];
            for (int index = 0; index < entitiesResult.Value.Length; index++)
            {
                var entity = entitiesResult.Value[index];

                dtos[index] = await FromEntityAsync(entity, GetDefaultInjectionRequest());
            }

            var result = SuccessOutres.WithValue(dtos);

            return result!;
        }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunResult<TDto?>> IEntityService<TContext>.Readonly<TDto, TId>.RetrieveById(IdRequest<TId> request)
        {
            var id = request.Id;

            var entityResult = await Repo.RetrieveByIdAsync(id);

            if (entityResult.IsFailed()) return entityResult.MapRunResult((TDto?)null);

            var dto = await FromEntityAsync(entityResult.Value, GetDefaultInjectionRequest());

            var result = SuccessOutres.WithValue(dto);

            return result!;
        }
    }

    public interface AppendOnly<TRepo, TEntity, TDto, TId> :
        Readonly<TRepo, TEntity, TDto, TId>,
        IEntityService<TContext>.AppendOnly<TDto, TId>,
        IValidationServiceProxy<TContext, TEntity>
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
        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunOutcome> IEntityService<TContext>.AppendOnly<TDto, TId>.Create(DataRequest<TDto> request)
        {
            var dto = request.Data;

            var entity = await FromDtoAsync(dto, GetDefaultInjectionRequest());

            if (entity is null)
            {
                return FailureOutres.WithMessage("Failed to create entity from DTO.");
            }

            var validationResult = Validate(entity);

            if (validationResult.IsFailed()) return validationResult;

            var result = await Repo.CreateAsync(entity);

            return result;
        }
    }

    public interface Crud<TRepo, TEntity, TDto, TId> :
        AppendOnly<TRepo, TEntity, TDto, TId>,
        IEntityService<TContext>.Crud<TDto, TId>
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
        [ServiceProxyHttpMethod(Verb = HttpVerb.Put)]
        async Task<IRunOutcome> IEntityService<TContext>.Crud<TDto, TId>.Update(DataRequest<TDto> request)
        {
            var dto = request.Data;

            var entityResult = await Repo.RetrieveByIdAsync(dto.Id);

            if (entityResult.IsFailed()) return entityResult;

            var entity = entityResult.Value;

            await InjectEntityAsync(entity, dto, GetDefaultInjectionRequest(new[] { nameof(entity.Id) }));

            var validationResult = Validate(entity);

            if (validationResult.IsFailed()) return validationResult;

            var result = await Repo.UpdateAsync(entity);

            return result;
        }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Put)]
        async Task<IRunOutcome> IEntityService<TContext>.Crud<TDto, TId>.CreateOrUpdate(DataRequest<TDto> request)
        {
            var dto = request.Data;

            var entity = (TEntity?)null;

            var entityResult = await Repo.RetrieveByIdAsync(dto.Id);

            if (entityResult is NotFoundOutres)
            {
                entity = await FromDtoAsync(dto, GetDefaultInjectionRequest());
            }
            else if (entityResult.IsFailed())
            {
                return entityResult;
            }
            else
            {
                entity = entityResult.Value;

                await InjectEntityAsync(entity, dto, GetDefaultInjectionRequest(new[] { nameof(entity.Id) }));
            }

            if (entity is null) return FailureOutres.WithMessage("Failed to get entity by DTO.");

            var validationResult = Validate(entity);

            if (validationResult.IsFailed()) return validationResult;

            var result = await Repo.CreateOrUpdateAsync(entity);

            return result;
        }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunOutcome> IEntityService<TContext>.Crud<TDto, TId>.Delete(DataRequest<TDto> request)
        {
            var dto = request.Data;

            var entityResult = await Repo.RetrieveByIdAsync(dto.Id);

            if (entityResult.IsFailed()) return entityResult;

            var entity = entityResult.Value;

            var result = await Repo.DeleteAsync(entity);

            return result;
        }

        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        async Task<IRunOutcome> IEntityService<TContext>.Crud<TDto, TId>.DeleteById(IdRequest<TId> request)
             => await Repo.DeleteByIdAsync(request.Id);
    }
}
