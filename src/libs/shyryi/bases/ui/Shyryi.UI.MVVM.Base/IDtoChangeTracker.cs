namespace Shyryi.UI.MVVM.Base;

public interface IDtoChangeTracker<TDto>
    where TDto : class, new()
{
    bool IsDirty { get; }

    IReadOnlyCollection<string> DirtyProperties { get; }

    bool IsPropertyDirty(string propertyName);

    void AcceptChanges();
}
