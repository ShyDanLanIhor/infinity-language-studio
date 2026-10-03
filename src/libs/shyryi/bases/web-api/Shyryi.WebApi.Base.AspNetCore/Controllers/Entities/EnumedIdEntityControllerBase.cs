using Microsoft.AspNetCore.Mvc;
using Shyryi.App.Base.Queries;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Entities.Infos;
using Shyryi.Shared.Base.Entities.Requests;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Interfaces.Providers;
using System.Numerics;

namespace Shyryi.WebApi.Base.AspNetCore.Controllers.Entities;

public abstract class EnumedIdEntityControllerBase<TDto, TId, TEnum> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    protected EnumedIdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(EnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>[]>>> RetrieveAsEnumedIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<EnumedIdInfo<TId, TEnum>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(EnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>[]>>> RetrieveAsEnumedIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<EnumedIdInfo<TId, TEnum>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(EnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<EnumedIdInfo<TId, TEnum>?>>> RetrieveAsEnumedIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<EnumedIdInfo<TId, TEnum>>(request.Id));
}
