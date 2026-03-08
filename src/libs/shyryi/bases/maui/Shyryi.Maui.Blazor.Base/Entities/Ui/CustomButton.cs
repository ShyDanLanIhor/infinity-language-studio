using BlazorBootstrap;

namespace Shyryi.Maui.Blazor.Base.Entities.Ui;

/// <summary>
/// Represents a custom button with specific properties and behavior.
/// </summary>
public class CustomButton
{
    /// <summary>
    /// Gets or sets the content displayed on the button.
    /// This property is required.
    /// </summary>
    public required string Content { get; set; }

    /// <summary>
    /// Gets or sets the action to be executed when the button is clicked.
    /// This property is required.
    /// </summary>
    public required Action OnClick { get; set; }

    /// <summary>
    /// Gets or sets the color of the button.
    /// This property is optional.
    /// </summary>
    public ButtonColor Color { get; set; }
}
