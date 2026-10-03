using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Shyryi.WebApi.Base.AspNetCore.Conventions;

namespace Shyryi.WebApi.Base.AspNetCore.Utils;

public static class EntityControllerUtil
{
    // The convention needs to know which handlers are registered, so it is added through DI rather than directly on MvcOptions.
    public static IMvcBuilder AddEntityControllers(this IMvcBuilder builder)
    {
        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<IConfigureOptions<MvcOptions>, EntityControllerMvcOptionsSetup>());

        return builder;
    }

    private sealed class EntityControllerMvcOptionsSetup :
        IConfigureOptions<MvcOptions>
    {
        private readonly IServiceProviderIsService _serviceProviderIsService;

        public EntityControllerMvcOptionsSetup(IServiceProviderIsService serviceProviderIsService)
        {
            _serviceProviderIsService = serviceProviderIsService;
        }

        public void Configure(MvcOptions options)
            => options.Conventions.Add(new EntityControllerConvention(_serviceProviderIsService));
    }
}
