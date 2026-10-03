using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

public abstract class ProvidedNameIdEntityControllerBase<TDto, TId> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : notnull
{
    protected ProvidedNameIdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(NamedIdInfo<>))]
    public Task<ActionResult<IRunResult<NamedIdInfo<TId>[]>>> RetrieveAsProvidedNameIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<NamedIdInfo<TId>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(NamedIdInfo<>))]
    public Task<ActionResult<IRunResult<NamedIdInfo<TId>[]>>> RetrieveAsProvidedNameIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedIdInfo<TId>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(NamedIdInfo<>))]
    public Task<ActionResult<IRunResult<NamedIdInfo<TId>?>>> RetrieveAsProvidedNameIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<NamedIdInfo<TId>>(request.Id));
}
