using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.DependencyInjection;
using Shyryi.Extras.Mediator.Utils;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using System.Reflection;

namespace Shyryi.WebApi.Base.AspNetCore.Conventions;

// Keeps entity controllers in sync with AddEntities: the registration, not the controller base class, defines what is exposed.
public class EntityControllerConvention :
    IControllerModelConvention
{
    private readonly IServiceProviderIsService _serviceProviderIsService;

    public EntityControllerConvention(IServiceProviderIsService serviceProviderIsService)
    {
        _serviceProviderIsService = serviceProviderIsService;
    }

    public void Apply(ControllerModel controller)
    {
        foreach (var action in controller.Actions.ToArray())
        {
            var entityRequestAttr = action.ActionMethod.GetCustomAttribute<EntityRequestAttribute>();
            if (entityRequestAttr is null) continue;

            var requestType = entityRequestAttr.CloseRequestType(action.ActionMethod.DeclaringType!);

            var handlerServiceType = MediatorUtil.GetRequestHandlerServiceType(requestType);
            if (_serviceProviderIsService.IsService(handlerServiceType)) continue;

            // A missing command handler means the entity is registered as Readonly/AppendOnly, so the endpoint is hidden.
            if (MediatorUtil.IsCommand(requestType))
            {
                controller.Actions.Remove(action);
                continue;
            }

            throw new InvalidOperationException($"Controller '{controller.ControllerType.Name}' exposes '{action.ActionMethod.Name}', but no handler is registered for '{requestType}'. Register the entity (and its info kind) with AddEntities.");
        }
    }
}
