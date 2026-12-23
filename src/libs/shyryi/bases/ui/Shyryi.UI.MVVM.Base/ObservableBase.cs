using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shyryi.UI.MVVM.Base;

// Minimal INotifyPropertyChanged base, so the MVVM core does not depend on an MVVM toolkit.
public abstract class ObservableBase :
    INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        => PropertyChanged?.Invoke(this, e);

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => OnPropertyChanged(new PropertyChangedEventArgs(propertyName));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;

        field = value;
        OnPropertyChanged(propertyName);

        return true;
    }
}
