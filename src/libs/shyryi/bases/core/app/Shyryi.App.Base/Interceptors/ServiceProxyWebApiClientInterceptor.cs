using Castle.DynamicProxy;
using Shyryi.App.Base.Configurations;
using Shyryi.App.Base.Entities.Infos;
using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Essentials.Utils;
using Shyryi.Outres.Entities.OutresBases;
using Shyryi.WebApi.Base.AspNetCore.Configurations;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Shyryi.App.Base.Interceptors;

internal class ServiceProxyWebApiClientInterceptor :
    IInterceptor
{
    private HttpClient _httpClient;
    private IDictionary<string, WebApiClientOperationInfo> _operations;

    internal ServiceProxyWebApiClientInterceptor(HttpClient httpClient, IDictionary<string, WebApiClientOperationInfo> operations)
    {
        _httpClient = httpClient;
        _operations = operations;
    }

    public void Intercept(IInvocation invocation)
    {
        var methodName = invocation.Method.Name;
        var arguments = invocation.Arguments;

        if (_operations.TryGetValue(methodName, out var operationInfo))
        {
            invocation.ReturnValue = operationInfo.Implementation.Invoke(this, new[] { operationInfo, arguments.SingleOrDefault() });
            return;
        }
        else
        {
            throw new InvalidOperationException($"Method {methodName} is unknown");
        }
    }

    internal static MethodInfo GetImplementationMethodInfo(Type resultType)
    {
        if (resultType == typeof(IRunOutcome))
        {
            return typeof(ServiceProxyWebApiClientInterceptor).GetMethod(nameof(PerformWebApiOperationForRunOutcomeAsync))!;
        }

        if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(IRunResult<>))
        {
            var implementationMethodInfo = typeof(ServiceProxyWebApiClientInterceptor).GetMethod(nameof(PerformWebApiOperationForRunResultAsync))!;

            var resultTypeArguments = resultType.GetGenericArguments();
            if (resultTypeArguments.Length != 1)
            {
                throw new ApplicationException($"Cannot find implementation method for result type {resultType.Name} in {nameof(ServiceProxyWebApiClientInterceptor)}");
            }

            var resultTypeArgument = resultTypeArguments[0];

            var genericMethod = implementationMethodInfo.MakeGenericMethod(resultTypeArgument);
            return genericMethod;
        }

        throw new ApplicationException($"Cannot find implementation method for result type {resultType.Name} in {nameof(ServiceProxyWebApiClientInterceptor)}");
    }

    public async Task<IRunResult<TValue>> PerformWebApiOperationForRunResultAsync<TValue>(WebApiClientOperationInfo info, object? argument)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(info.HttpMethod, info.Route);

            if (argument is not null)
            {
                var argumentJson = JsonSerializer.Serialize(argument, ServiceProxyConfiguration.JsonSerializerOptions);
                httpRequest.Content = new StringContent(argumentJson, Encoding.UTF8, "application/json");
            }

            var httpResponse = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);

            var resultTypeName = httpResponse.Headers.TryGetValues(ActionFilterConfiguration.ReturnTypeHeaderKey, out var values)
                               ? values.FirstOrDefault() : null;
            var resultType = resultTypeName is null ? null : Type.GetType(resultTypeName);

            if (httpResponse.IsSuccessStatusCode)
            {
                using (var stream = await httpResponse.Content.ReadAsStreamAsync().ConfigureAwait(false))
                {
                    IRunResult<TValue>? result = JsonSerializerUtil.DeserializeFromTypeOrGeneric<SuccessOutres<TValue>>(stream, resultType, ServiceProxyConfiguration.JsonSerializerOptions) as IRunResult<TValue>;

                    if (result is null)
                    {
                        result = FailureOutres.WithMessage<TValue>("Server returned null");
                    }

                    return result;
                }
            }
            else
            {
                var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

                JsonSerializerUtil.TryDeserializeFromTypeOrGeneric<FailureOutres<TValue>>(content, resultType, ServiceProxyConfiguration.JsonSerializerOptions, out var resultAsObj);

                var result = resultAsObj as IRunResult<TValue>;

                if (result is null)
                {
                    var failureResult = FailureOutres.WithMessage<TValue>("Server returned failed response");

                    if (JsonSerializerUtil.TryDeserialize<string[]>(content, ServiceProxyConfiguration.JsonSerializerOptions, out var errorMessages))
                    {
                        failureResult.Message = string.Join("|", errorMessages!);
                    }
                    else if (JsonSerializerUtil.TryDeserialize<string>(content, ServiceProxyConfiguration.JsonSerializerOptions, out var errorMessage))
                    {
                        failureResult.Message = errorMessage!;
                    }

                    result = failureResult;
                }

                return result;
            }
        }
        catch (OperationCanceledException)
        {
            var result = FailureOutres.WithMessage<TValue>("Operation was cancelled");

            return result;
        }
        catch (Exception e)
        {
            var result = FailureOutres.WithMessage<TValue>(e.GetBaseException().Message);

            return result;
        }
    }

    public async Task<IRunOutcome> PerformWebApiOperationForRunOutcomeAsync(WebApiClientOperationInfo info, object? argument)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(info.HttpMethod, info.Route);

            if (argument is not null)
            {
                var argumentJson = JsonSerializer.Serialize(argument, ServiceProxyConfiguration.JsonSerializerOptions);
                httpRequest.Content = new StringContent(argumentJson, Encoding.UTF8, "application/json");
            }

            var httpResponse = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);

            var resultTypeName = httpResponse.Headers.TryGetValues(ActionFilterConfiguration.ReturnTypeHeaderKey, out var values)
                               ? values.FirstOrDefault() : null;
            var resultType = resultTypeName is null ? null : Type.GetType(resultTypeName);

            if (httpResponse.IsSuccessStatusCode)
            {
                using (var stream = await httpResponse.Content.ReadAsStreamAsync().ConfigureAwait(false))
                {
                    IRunOutcome? result = JsonSerializerUtil.DeserializeFromTypeOrGeneric<SuccessOutres>(stream, resultType, ServiceProxyConfiguration.JsonSerializerOptions) as IRunOutcome;

                    if (result is null)
                    {
                        result = FailureOutres.WithMessage("Server returned null");
                    }

                    return result;
                }
            }
            else
            {
                var content = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

                JsonSerializerUtil.TryDeserializeFromTypeOrGeneric<FailureOutres>(content, resultType, ServiceProxyConfiguration.JsonSerializerOptions, out var resultAsObj);

                var result = resultAsObj as IRunOutcome;

                if (result is null)
                {
                    var failureResult = FailureOutres.WithMessage("Server returned failed response");

                    if (JsonSerializerUtil.TryDeserialize<string[]>(content, ServiceProxyConfiguration.JsonSerializerOptions, out var errorMessages))
                    {
                        failureResult.Message = string.Join("|", errorMessages!);
                    }
                    else if (JsonSerializerUtil.TryDeserialize<string>(content, ServiceProxyConfiguration.JsonSerializerOptions, out var errorMessage))
                    {
                        failureResult.Message = errorMessage!;
                    }

                    result = failureResult;
                }

                return result;
            }
        }
        catch (OperationCanceledException)
        {
            var result = FailureOutres.WithMessage("Operation was cancelled");

            return result;
        }
        catch (Exception e)
        {
            var result = FailureOutres.WithMessage(e.GetBaseException().Message);

            return result;
        }
    }
}
