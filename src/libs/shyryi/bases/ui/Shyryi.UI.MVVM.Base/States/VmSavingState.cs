using Shyryi.Extras.Castle.DtoProxies;

namespace Shyryi.UI.MVVM.Base.States;

public class VmSavingState<TDto> :
    VmBusyState
    where TDto : class, new()
{
    public DtoProxy<TDto> Proxy { get; }

    public VmSavingState(DtoProxy<TDto> proxy)
    {
        Proxy = proxy;
    }
}
