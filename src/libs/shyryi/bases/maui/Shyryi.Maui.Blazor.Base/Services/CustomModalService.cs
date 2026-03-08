using Shyryi.Maui.Blazor.Base.Entities.Options;

namespace Shyryi.Maui.Blazor.Base.Services;

/// <summary>
/// Provides methods to show and close modals in the application.
/// </summary>
public class CustomModalService
{
    internal event Action<ModalOptions>? OnShowInternal;

    /// <summary>
    /// Occurs when a modal is requested to be shown.
    /// </summary>
    public event Action? OnShow;

    /// <summary>
    /// Occurs when a modal is requested to be closed.
    /// </summary>
    public event Action? OnClose;

    /// <summary>
    /// Shows a modal with the specified options.
    /// </summary>
    /// <param name="options">The options that define the modal's appearance and behavior.</param>
    public void ShowModal(ModalOptions options)
    {
        OnShowInternal?.Invoke(options);
        OnShow?.Invoke();
    }

    /// <summary>
    /// Closes the currently shown modal.
    /// </summary>
    public void CloseModal()
    {
        OnClose?.Invoke();
    }
}

