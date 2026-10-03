using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

public abstract class IdEntityControllerBase<TDto, TId> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : notnull
{
    protected IdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(IdInfo<>))]
    public Task<ActionResult<IRunResult<IdInfo<TId>[]>>> RetrieveAsIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<IdInfo<TId>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(IdInfo<>))]
    public Task<ActionResult<IRunResult<IdInfo<TId>[]>>> RetrieveAsIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<IdInfo<TId>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(IdInfo<>))]
    public Task<ActionResult<IRunResult<IdInfo<TId>?>>> RetrieveAsIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<IdInfo<TId>>(request.Id));
}
