using Shyryi.UI.MVVM.Base.Drafts;

namespace Shyryi.UI.MVVM.Base.States;

public class VmEditingState<TDto> :
    VmState
    where TDto : class
{
    public IDtoDraft<TDto> Draft { get; }

    public VmEditingState(IDtoDraft<TDto> draft)
    {
        Draft = draft;
    }
}
