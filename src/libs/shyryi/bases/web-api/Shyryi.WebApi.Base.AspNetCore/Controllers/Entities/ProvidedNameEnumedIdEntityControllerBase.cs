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

public abstract class ProvidedNameEnumedIdEntityControllerBase<TDto, TId, TEnum> :
    EntityControllerBase<TDto, TId>
    where TDto : class
    where TId : INumber<TId>, IConvertible
    where TEnum : Enum
{
    protected ProvidedNameEnumedIdEntityControllerBase(IOutresActionResultProvider outres, ISender sender) :
        base(outres, sender)
    {
    }

    [HttpGet]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoAll<>), InfoType = typeof(NamedEnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsProvidedNameEnumedIdInfoAll()
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoAll<NamedEnumedIdInfo<TId, TEnum>>());

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoByIds<>), InfoType = typeof(NamedEnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>[]>>> RetrieveAsProvidedNameEnumedIdInfoByIds([FromBody] IdsRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoByIds<NamedEnumedIdInfo<TId, TEnum>>(request.Ids));

    [HttpPost]
    [EntityRequest(typeof(EntityQuery<,>.RetrieveInfoById<>), InfoType = typeof(NamedEnumedIdInfo<,>))]
    public Task<ActionResult<IRunResult<NamedEnumedIdInfo<TId, TEnum>?>>> RetrieveAsProvidedNameEnumedIdInfoById([FromBody] IdRequest<TId> request)
        => SendAsync(new EntityQuery<TDto, TId>.RetrieveInfoById<NamedEnumedIdInfo<TId, TEnum>>(request.Id));
}
