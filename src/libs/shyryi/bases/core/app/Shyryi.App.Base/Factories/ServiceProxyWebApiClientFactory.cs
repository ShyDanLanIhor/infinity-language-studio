using Castle.DynamicProxy;
using Shyryi.App.Base.Attributes;
using Shyryi.App.Base.Entities.Infos;
using Shyryi.App.Base.Entities.Options;
using Shyryi.App.Base.Interceptors;
using Shyryi.App.Base.IServices;
using Shyryi.App.Base.Utils;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.TextFormatting.Impl;
using Shyryi.Extras.TextFormatting.Utils;
using System.Reflection;

namespace Shyryi.App.Base.Factories;

internal class ServiceProxyWebApiClientFactory
{
    private readonly WebApiClientFactoryOptions _options;

    private ProxyGenerator _pg;
    private HttpClient _httpClient;
    public HttpClient HttpClient => _httpClient;

    public ServiceProxyWebApiClientFactory(HttpClient httpClient, WebApiClientFactoryOptions options)
    {
        _httpClient = httpClient;
        _options = options;

        _pg = new ProxyGenerator();
    }

    public TService CreateServiceProxy<TService>()
        where TService : class, IWebApiService
    {
        var serviceObj = CreateServiceProxy(typeof(TService));

        var service = serviceObj as TService;

        if (service == null)
        {
            throw new InvalidOperationException($"Cannot cast service proxy to type {typeof(TService).FullName}");
        }

        return service;
    }

    public object CreateServiceProxy(Type contractType)
    {
        var webApiServiceType = typeof(IWebApiService);

        if (!contractType.IsAssignableTo(webApiServiceType))
        {
            throw new InvalidOperationException($"Service proxy must be descendant of {nameof(IWebApiService)}");
        }

        if (!contractType.IsInterface)
        {
            throw new InvalidOperationException($"Service proxy must be an interface type, but {contractType.FullName} is not an interface.");
        }

        var trimmedServiceName = contractType.Name.TrimStart("I").TrimEnd("Service");
        var controllerName = trimmedServiceName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var controllerFormattedText)
                          && controllerFormattedText.TryFormatText(_options.ControllerNameFormat, out var controllerNameFormatted)
                           ? controllerNameFormatted.Text : null;
        if (controllerName is null) throw new ApplicationException($"Cannot create service proxy for {contractType.Name}: cannot format controller name.");

        var operations = new Dictionary<string, WebApiClientOperationInfo>();

        var methods = contractType.GetInterfaces()
                                  .Where(interfaceType => interfaceType.IsAssignableTo(webApiServiceType))
                                  .SelectMany(interfaceType => interfaceType.GetMethods())
                                  .Concat(contractType.GetMethods())
                                  .ToArray();

        foreach (var method in methods)
        {
            var serviceProxyHttpMethodAttr = method.GetCustomAttribute<ServiceProxyHttpMethodAttribute>(inherit: true);
            if (serviceProxyHttpMethodAttr == null) continue;

            var httpMethod = serviceProxyHttpMethodAttr.Verb.ToMethod();
            var methodName = method.Name;
            var actionName = methodName.StartFormatting().TryGetFormattedText(TextFormat.Existing.UpperCamelCase, out var actionFormattedText)
                          && actionFormattedText.TryFormatText(_options.ActionNameFormat, out var actionNameFormatted)
                           ? actionNameFormatted.Text : null;
            if (actionName is null) throw new ApplicationException($"Cannot create service proxy for {contractType.Name}, operation {methodName}: cannot format action name.");

            var parameters = method.GetParameters();
            if (parameters.Length > 1)
            {
                throw new ApplicationException($"Proxy cannot be generated for contract {contractType.Name}, operation {actionName}: it should have no more than one argument");
            }

            if (!typeof(Task).IsAssignableFrom(method.ReturnType)) // task - async invocation
            {
                throw new ApplicationException($"Proxy cannot be generated for contract {contractType.Name}, operation {actionName}: it should have Task or Task<T> return type");
            }

            if (!method.ReturnType.IsGenericType)
            {
                throw new ApplicationException();
            }

            var argumentType = parameters.SingleOrDefault()?.ParameterType;
            var resultType = method.ReturnType.GetGenericArguments().Single();

            if (!resultType.IsInterface)
            {
                throw new ApplicationException($"Proxy cannot be generated for contract {contractType.Name}, operation {methodName}: it should have return type as interface");
            }

            if (!resultType.IsAssignableTo(typeof(IRunOutcome)))
            {
                throw new ApplicationException($"Proxy cannot be generated for contract {contractType.Name}, operation {methodName}: it should have return type that implements {nameof(IRunOutcome)}");
            }

            var route = _options.ControllerTemplate
                                .Replace("[controller]", controllerName)
                                .Replace("[action]", actionName)
                                .TrimStart('/');

            var baseUrl = _options.BaseUrl?.TrimEnd('/')
                       ?? _httpClient.BaseAddress?.ToString().TrimEnd('/');

            if (baseUrl is null)
            {
                throw new ApplicationException($"Cannot create service proxy for {contractType.Name}: BaseUrl is not set in options or HttpClient's BaseAddress is not set.");
            }

            var implementation = ServiceProxyWebApiClientInterceptor.GetImplementationMethodInfo(resultType);

            var operation = new WebApiClientOperationInfo
            {
                Route = $"{baseUrl}/{route}",
                MethodName = methodName,
                Implementation = implementation,
                ArgumentType = argumentType,
                ResultType = resultType,
                HttpMethod = httpMethod,
            };

            operations.Add(methodName, operation);
        }

        var interceptor = new ServiceProxyWebApiClientInterceptor(_httpClient, operations);

        var proxy = _pg.CreateInterfaceProxyWithoutTarget(contractType, interceptor);
        return proxy;
    }
}