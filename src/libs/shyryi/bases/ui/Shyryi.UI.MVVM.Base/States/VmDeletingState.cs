namespace Shyryi.UI.MVVM.Base.States;

public class VmDeletingState<TDto> :
    VmBusyState
    where TDto : class, new()
{
    public TDto Dto { get; }

    public VmDeletingState(TDto dto)
    {
        Dto = dto;
    }
}
