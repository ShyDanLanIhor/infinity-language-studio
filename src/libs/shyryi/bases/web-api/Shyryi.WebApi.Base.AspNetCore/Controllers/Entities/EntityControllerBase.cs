using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Commands;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Controllers.Bases;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

// Command actions are removed by EntityControllerConvention when the entity is registered without them (Readonly/AppendOnly).
public abstract class EntityControllerBase<TDto, TId> :
    MediatorControllerBase
    where TDto : class
    where TId : notnull
{
    protected EntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveAll))]
    public Task<ActionResult<IRunResult<TDto[]>>> RetrieveAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveAll());

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveAsIdsAll))]
    public Task<ActionResult<IRunResult<TId[]>>> RetrieveAsIdsAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveAsIdsAll());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveByIds))]
    public Task<ActionResult<IRunResult<TDto[]>>> RetrieveByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveByIds(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveById))]
    public Task<ActionResult<IRunResult<TDto?>>> RetrieveById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveById(request.Id));

    [HttpPost]
    [EntityRequest(typeof(EntityCommand<,>.Create))]
    public Task<ActionResult<IRunOutcome>> Create([FromBody] DataRequest<TDto> request)
        => SendAsync(new EntityCommand<TDto, TId>.Create(request.Data));

    [HttpPut]
    [EntityRequest(typeof(EntityCommand<,>.Update))]
    public Task<ActionResult<IRunOutcome>> Update([FromBody] DataRequest<TDto> request)
        => SendAsync(new EntityCommand<TDto, TId>.Update(request.Data));

    [HttpPut]
    [EntityRequest(typeof(EntityCommand<,>.CreateOrUpdate))]
    public Task<ActionResult<IRunOutcome>> CreateOrUpdate([FromBody] DataRequest<TDto> request)
        => SendAsync(new EntityCommand<TDto, TId>.CreateOrUpdate(request.Data));

    [HttpPost]
    [EntityRequest(typeof(EntityCommand<,>.Delete))]
    public Task<ActionResult<IRunOutcome>> Delete([FromBody] DataRequest<TDto> request)
        => SendAsync(new EntityCommand<TDto, TId>.Delete(request.Data));

    [HttpPost]
    [EntityRequest(typeof(EntityCommand<,>.DeleteById))]
    public Task<ActionResult<IRunOutcome>> DeleteById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityCommand<TDto, TId>.DeleteById(request.Id));
}
