using Shyryi.Extras.Castle.Interceptors;
using Shyryi.UI.MVVM.Base;
using Shyryi.UI.MVVM.Infra.Nodes;

namespace Shyryi.UI.MVVM.Infra.Providers;

public sealed class DtoProxyChainProvider<TDto> :
    IDtoProxyChainProvider<TDto>
    where TDto : class, new()
{
    public IInterceptorNode? Build(TDto original)
        => new DtoChangeTrackingNode<TDto>(original);
}
