using Shyryi.Extras.Castle.DtoProxies;

namespace Shyryi.UI.MVVM.Base.States;

public class VmEditingState<TDto> :
    VmState
    where TDto : class, new()
{
    public DtoProxy<TDto> Proxy { get; }

    public VmEditingState(DtoProxy<TDto> proxy)
    {
        Proxy = proxy;
    }
}
