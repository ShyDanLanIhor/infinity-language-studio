using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

public abstract class PersonNamingIdEntityControllerBase<TDto, TId> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : notnull
{
    protected PersonNamingIdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(PersonNamingIdInfo<>))]
    public Task<ActionResult<IRunResult<PersonNamingIdInfo<TId>[]>>> RetrieveAsPersonNamingIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<PersonNamingIdInfo<TId>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(PersonNamingIdInfo<>))]
    public Task<ActionResult<IRunResult<PersonNamingIdInfo<TId>[]>>> RetrieveAsPersonNamingIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<PersonNamingIdInfo<TId>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(PersonNamingIdInfo<>))]
    public Task<ActionResult<IRunResult<PersonNamingIdInfo<TId>?>>> RetrieveAsPersonNamingIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<PersonNamingIdInfo<TId>>(request.Id));
}
