using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

public abstract class NamableIdEntityControllerBase<TDto, TId> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : notnull
{
    protected NamableIdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(NamableIdInfo<>))]
    public Task<ActionResult<IRunResult<NamableIdInfo<TId>[]>>> RetrieveAsNamableIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<NamableIdInfo<TId>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(NamableIdInfo<>))]
    public Task<ActionResult<IRunResult<NamableIdInfo<TId>[]>>> RetrieveAsNamableIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<NamableIdInfo<TId>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(NamableIdInfo<>))]
    public Task<ActionResult<IRunResult<NamableIdInfo<TId>?>>> RetrieveAsNamableIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<NamableIdInfo<TId>>(request.Id));
}
