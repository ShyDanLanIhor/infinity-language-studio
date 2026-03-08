using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shyryi.App.Base.Entities.Options;
using Shyryi.App.Base.Factories;
using Shyryi.App.Base.IServices;
using Shyryi.WebApi.Base.AspNetCore.Configurations;
using System;
using System.Net.Http;

namespace Shyryi.App.Base.Utils;

public static class ServiceProxyUtil
{
    public class UsageOptions
    {
        public WebApiClientFactoryOptions FactoryOptions { get; set; } = null!;

        internal List<Type> ServiceProxyTypes = [];

        internal Action<HttpClient>? HttpClientAction { get; set; }

        public UsageOptions AddService<TService>()
            where TService : class, IWebApiService
        {
            ServiceProxyTypes.Add(typeof(TService));
            return this;
        }

        public UsageOptions AddHttpClient(Action<HttpClient> action)
        {
            HttpClientAction = action;

            return this;
        }
    }

    public static IServiceCollection AddServiceProxy(this IServiceCollection services, Action<UsageOptions>? configure = null)
    {
        var options = new UsageOptions();

        configure?.Invoke(options);

        options.FactoryOptions ??= new WebApiClientFactoryOptions();

        var httpClientAction = options.HttpClientAction
                            ?? (httpClient =>
                               {
                                   if (options.FactoryOptions.BaseUrl is not null)
                                   {
                                       httpClient.BaseAddress = new Uri(options.FactoryOptions.BaseUrl);
                                   }
                                   else
                                   {
                                       throw new InvalidOperationException("Base URL must be provided either in FactoryOptions or UsageOptions.");
                                   }
                               });

        services.AddHttpClient(ServiceProxyConfiguration.ServiceProxyHttpClientKey, httpClientAction);

        services.AddScoped(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(ServiceProxyConfiguration.ServiceProxyHttpClientKey);

            return new ServiceProxyWebApiClientFactory(httpClient, options.FactoryOptions);
        });

        var distinctServiceTypes = options.ServiceProxyTypes.Distinct().ToArray();

        foreach (var serviceType in distinctServiceTypes)
        {
            services.AddScoped(serviceType, sp =>
            {
                var factory = sp.GetRequiredService<ServiceProxyWebApiClientFactory>();

                return factory.CreateServiceProxy(serviceType);
            });
        }

        return services;
    }
}
