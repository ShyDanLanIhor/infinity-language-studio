using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Enums;
using Shyryi.Essentials.Interfaces.WithId;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.Shared.Base.IData;

namespace Shyryi.App.Base.IServices;

public interface IEntityService<TContext> :
    IDbServiceBase<TContext>,
    IWebApiService
    where TContext : IDbDataContext
{
    public interface Readonly<TDto, TId> :
        IEntityService<TContext>
        where TDto : class
        where TId : notnull
    {

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<TDto[]>> RetrieveAll();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<TId[]>> RetrieveAsIdsAll();

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<TDto[]>> RetrieveByIds(IdsRequest<TId> request);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Get)]
        public Task<IRunResult<TDto?>> RetrieveById(IdRequest<TId> request);
    }

    public interface AppendOnly<TDto, TId> :
        Readonly<TDto, TId>
        where TDto : class
        where TId : notnull
    {
        [ServiceProxyHttpMethod(Verb = HttpVerb.Post)]
        public Task<IRunOutcome> Create(DataRequest<TDto> request);
    }

    public interface Crud<TDto, TId> :
        AppendOnly<TDto, TId>
        where TDto : class, IIdentifiable<TId>
        where TId : notnull
    {
        [ServiceProxyHttpMethod(Verb = HttpVerb.Put)]
        public Task<IRunOutcome> Update(DataRequest<TDto> request);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Put)]
        public Task<IRunOutcome> CreateOrUpdate(DataRequest<TDto> request);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Delete)]
        public Task<IRunOutcome> Delete(DataRequest<TDto> request);

        [ServiceProxyHttpMethod(Verb = HttpVerb.Delete)]
        public Task<IRunOutcome> DeleteById(IdRequest<TId> request);
    }
}
