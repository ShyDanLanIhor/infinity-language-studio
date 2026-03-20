using Shyryi.Extras.Castle.Interceptors;

namespace Shyryi.UI.MVVM.Base;

public interface ICustomizesDtoProxyChain<TDto>
    where TDto : class, new()
{
    IInterceptorNode? Customize(TDto original, IInterceptorNode? standardChain);
}
