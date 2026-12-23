using Shyryi.Shared.Base.IServices;
using Shyryi.WebApi.Base.AspNetCore.Entities.Access;
using System.Linq.Expressions;
using System.Reflection;

namespace Shyryi.WebApi.Base.AspNetCore.Entities.Options;

public sealed class WebApiServiceEndpointOptions<TService>
    where TService : IWebApiService
{
    private readonly Dictionary<MethodInfo, WebApiAccess> _methodAccess = new();

    // The rule of every endpoint of the service without a method rule. Null leaves them to the app's fallback policy.
    public WebApiAccess? Access { get; set; }

    internal IReadOnlyDictionary<MethodInfo, WebApiAccess> MethodAccess => _methodAccess;

    // Gives one endpoint its own rule, used instead of Access (not in addition to it): Method(lessons => lessons.GetByUserId, ...).
    public WebApiServiceEndpointOptions<TService> Method(Expression<Func<TService, Delegate>> method, WebApiAccess access)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(access);

        var methodInfo = GetMethodInfo(method);
        if (!_methodAccess.TryAdd(methodInfo, access))
        {
            throw new InvalidOperationException($"Method '{methodInfo.Name}' already has an access rule.");
        }

        return this;
    }

    // A method group compiles to Convert(methodInfo.CreateDelegate(delegateType, target)), with the MethodInfo as a constant.
    private static MethodInfo GetMethodInfo(Expression<Func<TService, Delegate>> method)
        => method.Body is UnaryExpression { NodeType: ExpressionType.Convert, Operand: MethodCallExpression { Object: ConstantExpression { Value: MethodInfo methodInfo } } }
         ? methodInfo
         : throw new ArgumentException($"Select a method of '{typeof(TService).Name}' as a method group, e.g. service => service.GetByUserId.", nameof(method));
}
