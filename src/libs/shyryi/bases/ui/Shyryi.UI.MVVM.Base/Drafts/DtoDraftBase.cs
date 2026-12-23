using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shyryi.UI.MVVM.Base.Drafts;

// Base of the drafts generated for [DtoDraft] classes; a property is dirty while its value differs from the original.
public abstract class DtoDraftBase<TDto> :
    IDtoDraft<TDto>
    where TDto : class
{
    private readonly HashSet<string> _dirtyProperties = new(StringComparer.Ordinal);

    protected DtoDraftBase(TDto original)
    {
        Original = original ?? throw new ArgumentNullException(nameof(original));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public TDto Original { get; private set; }

    public bool IsDirty => _dirtyProperties.Count > 0;

    public IReadOnlyCollection<string> DirtyProperties => _dirtyProperties;

    public bool IsPropertyDirty(string propertyName) => _dirtyProperties.Contains(propertyName);

    public abstract TDto ToDto();

    public void AcceptChanges()
    {
        var wasDirty = IsDirty;

        Original = ToDto();
        _dirtyProperties.Clear();

        OnPropertyChanged(nameof(Original));
        if (wasDirty)
        {
            OnPropertyChanged(nameof(DirtyProperties));
            OnPropertyChanged(nameof(IsDirty));
        }
    }

    public void RejectChanges() => RestoreOriginal();

    // Generated: assigns every property back from Original through its setter.
    protected abstract void RestoreOriginal();

    protected bool SetDraftProperty<T>(ref T field, T value, T originalValue, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;

        field = value;
        OnPropertyChanged(propertyName);

        UpdateDirtyState(propertyName, !EqualityComparer<T>.Default.Equals(value, originalValue));

        return true;
    }

    // Collections are copied into an observable collection, so adding or removing items is tracked as well.
    protected ObservableCollection<T> CreateCollection<T>(string propertyName, IEnumerable<T>? source, Func<TDto, IEnumerable<T>?> selectOriginal)
    {
        var collection = new ObservableCollection<T>(source ?? Enumerable.Empty<T>());

        collection.CollectionChanged += (_, _) => UpdateDirtyState(propertyName, !collection.SequenceEqual(selectOriginal(Original) ?? Enumerable.Empty<T>()));

        return collection;
    }

    protected static void ResetCollection<T>(ObservableCollection<T> collection, IEnumerable<T>? source)
    {
        collection.Clear();

        foreach (var item in source ?? Enumerable.Empty<T>())
        {
            collection.Add(item);
        }
    }

    protected virtual void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void UpdateDirtyState(string propertyName, bool isDirty)
    {
        var wasDirty = IsDirty;

        var changed = isDirty ? _dirtyProperties.Add(propertyName) : _dirtyProperties.Remove(propertyName);
        if (!changed) return;

        OnPropertyChanged(nameof(DirtyProperties));
        if (wasDirty != IsDirty) OnPropertyChanged(nameof(IsDirty));
    }
}
