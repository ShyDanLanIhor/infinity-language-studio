using Microsoft.AspNetCore.Mvc;
using Shyryi.WebApi.Base.AspNetCore.Conventions;

namespace Shyryi.WebApi.Base.AspNetCore.Utils;

public static class ServiceProxyControllerUtil
{
    public class ServiceProxyControllerOptions
    {
        public ServiceProxyControllerConvention.Options ConventionOptions { get; set; } = new ServiceProxyControllerConvention.Options();
    }

    public static void AddServiceProxyControllers(this MvcOptions mvcOptions, Action<ServiceProxyControllerOptions>? configure = null)
    {
        var options = new ServiceProxyControllerOptions();

        configure?.Invoke(options);

        var convention = new ServiceProxyControllerConvention(options.ConventionOptions);

        mvcOptions.Conventions.Add(convention);
    }
}
