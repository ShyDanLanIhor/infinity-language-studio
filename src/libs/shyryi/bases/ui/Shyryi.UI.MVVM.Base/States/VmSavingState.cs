using Shyryi.UI.MVVM.Base.Drafts;

namespace Shyryi.UI.MVVM.Base.States;

public class VmSavingState<TDto> :
    VmBusyState
    where TDto : class
{
    public IDtoDraft<TDto> Draft { get; }

    public VmSavingState(IDtoDraft<TDto> draft)
    {
        Draft = draft;
    }
}
