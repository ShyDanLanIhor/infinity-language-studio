using Shyryi.Essentials.OutcomeResult.Interfaces;

namespace Shyryi.UI.MVVM.Base;

public interface ILoadableVm
{
    public Task<IRunOutcome> LoadAsync(CancellationToken cancellationToken = default);
}

public interface ILoadableVm<TDto> :
    ILoadableVm
{
    public new Task<IRunResult<TDto>> LoadAsync(CancellationToken cancellationToken = default);
}
