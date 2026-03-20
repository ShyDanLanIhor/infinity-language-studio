using Shyryi.Essentials.OutcomeResult.Impl;

namespace Shyryi.UI.MVVM.Base.Guards;

public interface IVmReadOnlyGuard<TAction>
{
    public OutcomeStruct Check();
}
