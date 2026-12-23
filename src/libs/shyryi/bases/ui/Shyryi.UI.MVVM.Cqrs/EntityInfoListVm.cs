using Shyryi.Essentials.OutcomeResult.Interfaces;
using Shyryi.Extras.Mediator.Interfaces;
using Shyryi.Shared.Base.Queries;
using Shyryi.UI.MVVM.Base;
using System.ComponentModel;

namespace Shyryi.UI.MVVM.Cqrs;

// Lightweight projections (IdInfo, NamedIdInfo...) of all entities, e.g. for pickers and combo boxes.
public class EntityInfoListVm<TDto, TId, TInfo> :
    ReadOnlyDtoVmBase<TInfo[]>
    where TDto : class
    where TId : notnull
    where TInfo : class
{
    public EntityInfoListVm(ISender sender)
    {
        Sender = sender;
    }

    protected ISender Sender { get; }

    public IReadOnlyList<TInfo> Items => Dto ?? Array.Empty<TInfo>();

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(VmState)) OnPropertyChanged(nameof(Items));
    }

    protected override Task<IRunResult<TInfo[]>> LoadInternalAsync(CancellationToken cancellationToken)
        => Sender.Send(new EntityQuery<TDto, TId>.RetrieveInfoAll<TInfo>(), cancellationToken);
}
