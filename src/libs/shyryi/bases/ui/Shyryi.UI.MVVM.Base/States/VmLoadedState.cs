namespace Shyryi.UI.MVVM.Base.States;

public class VmLoadedState<TDto> :
    VmState
{
    public TDto Dto { get; }

    public VmLoadedState(TDto dto)
    {
        Dto = dto;
    }
}
