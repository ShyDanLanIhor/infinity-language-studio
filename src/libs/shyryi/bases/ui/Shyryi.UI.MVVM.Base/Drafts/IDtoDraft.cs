using System.ComponentModel;

namespace Shyryi.UI.MVVM.Base.Drafts;

// Editable working copy of a DTO: views bind to it, it tracks what changed and never touches the original.
public interface IDtoDraft<TDto> :
    INotifyPropertyChanged
    where TDto : class
{
    public TDto Original { get; }

    public bool IsDirty { get; }

    public IReadOnlyCollection<string> DirtyProperties { get; }

    public bool IsPropertyDirty(string propertyName);

    // New DTO with the current values; the original stays untouched.
    public TDto ToDto();

    // Current values become the new original.
    public void AcceptChanges();

    // Current values are reset to the original.
    public void RejectChanges();
}
