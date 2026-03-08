using Shyryi.Maui.Blazor.Base.Entities.Ui;
using Shyryi.Maui.Blazor.Base.Enums;

namespace Shyryi.Maui.Blazor.Base.Entities.Options;

/// <summary>
/// Represents the options for configuring a modal dialog.
/// </summary>
public class ModalOptions
{
    /// <summary>
    /// Gets or sets the header style of the modal.
    /// Default is <see cref="ModalHeader.Default"/>.
    /// </summary>
    public ModalHeader Header { get; set; } = ModalHeader.Default;

    /// <summary>
    /// Gets or sets the title of the modal.
    /// Default is an empty string.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the message displayed in the modal.
    /// Default is an empty string.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the template for the body content of the modal.
    /// Default is an empty string.
    /// </summary>
    public string BodyTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the collection of footer buttons for the modal.
    /// Default is an empty collection.
    /// </summary>
    public IEnumerable<CustomButton> FooterButtons { get; set; } = Enumerable.Empty<CustomButton>();

    /// <summary>
    /// Gets or sets the template for the footer of the modal.
    /// Default is an empty string.
    /// </summary>
    public string FooterTemplate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether to use a static backdrop.
    /// Default is <c>false</c>.
    /// </summary>
    public bool UseStaticBackdrop { get; set; } = false;

    /// <summary>
    /// Gets or sets a value indicating whether to close the modal when the Escape key is pressed.
    /// Default is <c>false</c>.
    /// </summary>
    public bool CloseOnEscape { get; set; } = false;

    /// <summary>
    /// Gets or sets the icon displayed for closing the modal.
    /// Default is <see cref="ModalCloseIcon.None"/>.
    /// </summary>
    public ModalCloseIcon CloseIcon { get; set; } = ModalCloseIcon.None;
}

