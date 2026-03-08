using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.IServices;
using Shyryi.App.Base.Utils;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Essentials.Utils.Reflection;
using Shyryi.Extras.TextFormatting.Impl;
using Shyryi.Extras.TextFormatting.Utils;
using Shyryi.WebApi.Base.AspNetCore.Attributes;
using Shyryi.WebApi.Base.AspNetCore.Configurations;
using System.Reflection;

namespace Shyryi.WebApi.Base.AspNetCore.Conventions;

public class ServiceProxyControllerConvention :
    IControllerModelConvention
{
    private readonly Options _options;
    public ServiceProxyControllerConvention(Options options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public class Options
    {
        public string ControllerTemplate { get; set; } = ServiceProxyConfiguration.ControllerTemplate;
        public TextFormat ControllerNameFormat { get; set; } = ServiceProxyConfiguration.ControllerNameFormat;
        public TextFormat ActionNameFormat { get; set; } = ServiceProxyConfiguration.ActionNameFormat;
    }

    public void Apply(ControllerModel controller)
    {
        var serviceProxyControllerAttr = controller.ControllerType.GetCustomAttribute<ServiceProxyControllerAttribute>();
        if (serviceProxyControllerAttr is null) return;

        controller.Selectors.Clear();

        var controllerName = controller.ControllerName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var controllerFormattedText)
                          && controllerFormattedText.TryFormatText(_options.ControllerNameFormat, out var controllerNameFormatted)
                           ? controllerNameFormatted.Text : null;
        if (controllerName is null) throw new InvalidOperationException($"Failed to format controller name '{controller.ControllerName}' using format '{_options.ControllerNameFormat}'.");
        controller.ControllerName = controllerName;

        var controllerRouteAttr = new RouteAttribute(_options.ControllerTemplate);
        var controllerAttrRouteModel = new AttributeRouteModel(controllerRouteAttr);
        var controllerSelector = new SelectorModel
        {
            AttributeRouteModel = controllerAttrRouteModel,
        };

        controller.Selectors.Add(controllerSelector);

        // Apply controller-level authorization once (will be overridden by per-action AllowAnonymous or Authorize)
        if (serviceProxyControllerAttr.Roles.NotNullNorEmpty())
        {
            var authorizeAtController = new AuthorizeAttribute
            {
                Roles = string.Join(',', serviceProxyControllerAttr.Roles),
            };
            controllerSelector.EndpointMetadata.Add(authorizeAtController);
        }

        var webApiServiceInterfaceTypes = controller.ControllerType.GetInterfaces()
                                                    .Where(interfaceType => interfaceType.IsAssignableTo(typeof(IWebApiService)))
                                                    .ToArray();

        var serviceProxyEndpointSerringsAttrs = controller.ControllerType.GetCustomAttributes<ServiceProxyEndpointSettingsAttribute>();

        foreach (var webApiServiceInterfaceType in webApiServiceInterfaceTypes)
        {
            var webApiServiceInterfaceMap = controller.ControllerType.GetInterfaceMap(webApiServiceInterfaceType);

            for (var index = 0; index < webApiServiceInterfaceMap.InterfaceMethods.Length; index++)
            {
                var interfaceMethod = webApiServiceInterfaceMap.InterfaceMethods[index];
                if (interfaceMethod.IsGetter() || interfaceMethod.IsSetter()) continue;

                var implementationMethod = webApiServiceInterfaceMap.TargetMethods[index];

                var serviceProxyHttpMethodAttr = interfaceMethod.GetCustomAttribute<ServiceProxyHttpMethodAttribute>();
                if (serviceProxyHttpMethodAttr is null) continue;

                var httpMethod = serviceProxyHttpMethodAttr.Verb.ToMethod();

                var actionName = implementationMethod.Name;
                if (actionName.Contains('.'))
                {
                    actionName = actionName.Split('.').Last();
                }

                var action = controller.Actions.FirstOrDefault(action => action.ActionName == actionName);
                if (action is null) continue;

                action.Selectors.Clear();

                actionName = actionName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var actionFormattedText)
                          && actionFormattedText.TryFormatText(_options.ActionNameFormat, out var actionNameFormatted)
                           ? actionNameFormatted.Text : null;
                if (actionName is null) throw new InvalidOperationException($"Failed to format action name '{implementationMethod.Name}' using format '{_options.ActionNameFormat}'.");

                action.ActionName = actionName;

                var httpMethodNames = httpMethod.ToString().ToUpperInvariant().ValueAsEnumerable();
                var httpMethodActionConstraint = new HttpMethodActionConstraint(httpMethodNames);

                var methodSelector = new SelectorModel
                {
                    ActionConstraints = { httpMethodActionConstraint },
                };

                var httpMethodMetadata = new HttpMethodMetadata(httpMethodNames);
                methodSelector.EndpointMetadata.Add(httpMethodMetadata);

                var serviceProxyEndpointSerringsAttr = serviceProxyEndpointSerringsAttrs.SingleOrDefault(attr => attr.ControllerMethods.Contains(implementationMethod.Name));

                // Authorization handling (per action)
                var allowAnonymous = serviceProxyEndpointSerringsAttr?.AllowAnonymous
                                  ?? serviceProxyHttpMethodAttr.AllowAnonymous;
                var roles = serviceProxyEndpointSerringsAttr?.Roles
                         ?? serviceProxyHttpMethodAttr.Roles;

                // Treat AllowAnonymous as authoritative; also treat Roles = [] as anonymous for backward compatibility
                if (allowAnonymous || (serviceProxyHttpMethodAttr.Roles is { Length: 0 }))
                {
                    methodSelector.EndpointMetadata.Add(new AllowAnonymousAttribute());
                }
                else if (roles is { Length: > 0 })
                {
                    var authorizeAttr = new AuthorizeAttribute
                    {
                        Roles = string.Join(',', roles),
                    };
                    methodSelector.EndpointMetadata.Add(authorizeAttr);
                }
                // else: no method-level metadata => inherit controller-level (if any).

                action.Selectors.Add(methodSelector);
            }
        }
    }
}
