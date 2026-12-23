using Microsoft.Extensions.DependencyInjection;
using Shyryi.WebApi.Client.Entities.Options;
using Shyryi.WebApi.Client.Utils;

namespace InfinityLanguageStudio.Client.Core.Utils;

public static class IlsWebApiUtil
{
    // The ILS contracts (ILessonService, ...) as typed clients, plus ISender for sending the same requests directly.
    // Returns the HttpClient builder, so the app can add handlers (e.g. a bearer token handler) or resilience.
    public static IHttpClientBuilder AddIlsWebApi(this IServiceCollection services, Uri baseAddress, Action<WebApiSenderOptions>? configure = null)
    {
        services.AddIlsWebApiClients();

        return services.AddWebApiSender(options =>
        {
            options.BaseAddress = baseAddress;

            options.MapIlsWebApiClients();

            configure?.Invoke(options);
        });
    }
}
