using Microsoft.Extensions.DependencyInjection;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.WebApi.Client.Entities.Options;
using Shyryi.WebApi.Client.Impl;

namespace Shyryi.WebApi.Client.Utils;

public static class WebApiSenderUtil
{
    // Returns the HttpClient builder, so the app can add handlers (e.g. a bearer token handler) or resilience.
    public static IHttpClientBuilder AddWebApiSender(this IServiceCollection services, Action<WebApiSenderOptions> configure)
    {
        var options = new WebApiSenderOptions();

        configure(options);

        services.AddSingleton(new WebApiEndpointMap(options));

        return services.AddHttpClient<ISender, WebApiSender>(client =>
        {
            if (options.BaseAddress is not null)
            {
                client.BaseAddress = EnsureTrailingSlash(options.BaseAddress);
            }
        });
    }

    // Without a trailing slash a relative route would replace the last segment of the base address.
    private static Uri EnsureTrailingSlash(Uri baseAddress)
        => baseAddress.OriginalString.EndsWith('/') ? baseAddress : new Uri(baseAddress.OriginalString + "/");
}
