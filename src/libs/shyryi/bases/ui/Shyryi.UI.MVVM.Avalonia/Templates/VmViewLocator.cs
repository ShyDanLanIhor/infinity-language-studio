using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace Shyryi.UI.MVVM.Avalonia.Templates;

// Explicit view model -> view registry instead of name conventions and Type.GetType, so it stays AOT- and trim-safe.
// Add it to Application.DataTemplates; a ContentControl then renders any registered view model with its view.
public sealed class VmViewLocator :
    IDataTemplate
{
    private readonly Dictionary<Type, Func<Control>> _viewFactories = new();

    public VmViewLocator Register<TVm, TView>()
        where TView : Control, new()
        => Register<TVm>(static () => new TView());

    public VmViewLocator Register<TVm>(Func<Control> createView)
    {
        _viewFactories[typeof(TVm)] = createView;

        return this;
    }

    public bool Match(object? data) => data is not null && FindViewFactory(data.GetType()) is not null;

    public Control? Build(object? param) => param is null ? null : FindViewFactory(param.GetType())?.Invoke();

    // Walks base types, so a view registered for a base view model also serves its derived ones.
    private Func<Control>? FindViewFactory(Type? viewModelType)
    {
        for (var type = viewModelType; type is not null; type = type.BaseType)
        {
            if (_viewFactories.TryGetValue(type, out var createView)) return createView;
        }

        return null;
    }
}
