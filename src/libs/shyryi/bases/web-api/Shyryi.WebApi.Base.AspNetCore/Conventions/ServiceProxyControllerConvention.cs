using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Shyryi.Essentials.Utils;
using Shyryi.Essentials.Utils.Primitive;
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

        var serviceProxyEndpointSettingsAttrs = controller.ControllerType.GetCustomAttributes<ServiceProxyEndpointSettingsAttribute>();

        foreach (var action in controller.Actions)
        {
            var methodName = action.ActionMethod.Name;

            var actionName = action.ActionName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var actionFormattedText)
                          && actionFormattedText.TryFormatText(_options.ActionNameFormat, out var actionNameFormatted)
                           ? actionNameFormatted.Text : null;
            if (actionName is null) throw new InvalidOperationException($"Failed to format action name '{action.ActionName}' using format '{_options.ActionNameFormat}'.");

            action.ActionName = actionName;

            var serviceProxyEndpointSettingsAttr = serviceProxyEndpointSettingsAttrs.SingleOrDefault(attr => attr.ControllerMethods.Contains(methodName));

            // HTTP method and action-level [AllowAnonymous]/[Authorize] stay as declared on the action; only the route is unified.
            foreach (var selector in action.Selectors)
            {
                selector.AttributeRouteModel = null;

                if (serviceProxyEndpointSettingsAttr is null) continue;

                if (serviceProxyEndpointSettingsAttr.AllowAnonymous)
                {
                    selector.EndpointMetadata.Add(new AllowAnonymousAttribute());
                }
                else if (serviceProxyEndpointSettingsAttr.Roles.NotNullNorEmpty())
                {
                    var authorizeAttr = new AuthorizeAttribute
                    {
                        Roles = string.Join(',', serviceProxyEndpointSettingsAttr.Roles),
                    };
                    selector.EndpointMetadata.Add(authorizeAttr);
                }
            }
        }
    }
}
