using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Queries;
using Shyryi.UI.MVVM.Base;
using System.ComponentModel;

namespace Shyryi.UI.MVVM.Cqrs;

// All entities of TDto through EntityQuery.RetrieveAll.
public class EntityListVm<TDto, TId> :
    ReadOnlyDtoVmBase<TDto[]>
    where TDto : class
    where TId : notnull
{
    public EntityListVm(ISender sender)
    {
        Sender = sender;
    }

    protected ISender Sender { get; }

    public IReadOnlyList<TDto> Items => Dto ?? Array.Empty<TDto>();

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(VmState)) OnPropertyChanged(nameof(Items));
    }

    protected override Task<IRunResult<TDto[]>> LoadInternalAsync(CancellationToken cancellationToken)
        => Sender.Send(new EntityQuery<TDto, TId>.RetrieveAll(), cancellationToken);
}
